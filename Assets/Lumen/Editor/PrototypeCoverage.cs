using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Lumen.Simulation;
using Phase=UnityEngine.InputSystem.TouchPhase;

namespace Lumen.Editor
{
    public static partial class PrototypeTests
    {
        static void Boundaries()
        {
            int a=Settlement.Id(7,5), b=Settlement.Id(9,5), c=Settlement.Id(11,5);
            var rules=Data();
            rules.start=new[]{7,5,0,0};
            var s=new Settlement(rules);
            Expect(s.Build(Site.Workshop,a)==Result.Ok && s.Build(Site.Workshop,b)==Result.Ok,"Two shops");
            s.Advance();
            Expect(s.Stock(0)==1 && s.Free(0)==0 && s.Free(1)==0 && s.Incoming(3)==1,
                "Two workshops must not reserve the last input twice");
            s.Advance();
            Expect(s.Stock(0)==0 && s.Stock(1)==0 && s.People[0].Cargo(0)==1,"Collection");
            rules=Data();
            rules.start=new[]{12,10,5,5};
            var housing=new Settlement(rules);
            Expect(housing.Build(Site.Home,a)==Result.Ok && housing.Build(Site.Home,b)==Result.Ok,"Housing");
            int before=housing.Stock(0);
            Expect(housing.Build(Site.Home,c)==Result.Limit && housing.People.Count==7 &&
                housing.Stock(0)==before && housing.At(c)==Site.Empty,"No partial spawn or debit");
            Expect(housing.Build(Site.Rock,c)==Result.Invalid,"Illegal site");
            rules=Data();
            rules.recipe[0]=-1;
            bool rejected=false;
            try { new Settlement(rules); } catch(ArgumentException) { rejected=true; }
            Expect(rejected,"Negative recipe");
            Debug.Log("M1 PASS: competing reservations, cargo, population cap, invalid commands and recipe");

            var first=new Settlement(Data());
            var second=new Settlement(Data());
            for(int t=0;t<2000;t++)
            {
                if(t==0 || t==250 || t==600)
                {
                    int plot=t==0?a:t==250?b:c;
                    var kind=t==0?Site.Workshop:Site.Home;
                    Expect(first.Build(kind,plot)==second.Build(kind,plot),"Command mismatch");
                }
                first.Advance(); second.Advance();
                Expect(first.People.Count==second.People.Count && first.Produced==second.Produced,"Replay count");
                for(int i=0;i<4;i++)
                    Expect(first.Stock(i)==second.Stock(i) && first.Free(i)==second.Free(i)
                        && first.Incoming(i)==second.Incoming(i) && (i==3 || first.Remaining(i)==second.Remaining(i)),"Replay inventory");
                for(int j=0;j<first.People.Count;j++)
                {
                    var x=first.People[j]; var y=second.People[j];
                    Expect(x.Task==y.Task && x.Target==y.Target && x.Cell==y.Cell && x.From==y.From,"Replay worker");
                    for(int i=0;i<4;i++) Expect(x.Cargo(i)==y.Cargo(i),"Replay cargo");
                }
            }
            Debug.Log("M1 PASS: 2000 ticks, same-process paired simulation");
        }

        static void Gestures(StoneAgePrototype demo,Camera camera,float scale)
        {
            var device=InputSystem.AddDevice<Touchscreen>();
            void Touch(int id,Phase phase,Vector2 point)
            {
                InputSystem.QueueStateEvent(device,new TouchState{touchId=id,phase=phase,position=point});
                InputSystem.Update();
                demo.SendMessage("InputFrame");
                demo.SendMessage("Frame");
            }
            void Tap(Vector2 p)
            {
                Touch(1,Phase.Began,p);
                Touch(1,Phase.Ended,p);
            }
            try
            {
                var name=typeof(StoneAgePrototype).GetMethod("NameOf",BindingFlags.NonPublic|BindingFlags.Instance);
                string Wood()=>(string)name.Invoke(demo,new object[]{0});
                var area=Screen.safeArea;
                var language=area.max-new Vector2(40,28)*scale;
                var status=typeof(StoneAgePrototype).GetMethod("Status",BindingFlags.NonPublic|BindingFlags.Instance);
                var label=new GUIStyle {font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"),fontStyle=FontStyle.Bold,fontSize=14,wordWrap=true};
                foreach(var kind in new[]{Site.Home,Site.Workshop})
                {
                    demo.SendMessage("Plan",kind);
                    for(int i=0;i<2;i++)
                    {
                        var hint=new GUIContent((string)status.Invoke(demo,null));
                        float line=label.CalcSize(hint).x;
                        foreach(var screen in new[]{new Vector2(1920,1080),new Vector2(1024,768),new Vector2(2200,980)})
                        {
                            float factor=Mathf.Min(screen.x/960f,screen.y/450f);
                            float available=screen.x/factor-634-8;
                            Expect(label.CalcHeight(hint,available)<=44,"Construction hint too tall: "+hint.text);
                        }
                        Debug.Log($"M1 HUD: {kind}, {Wood()}, one-line width {line}, minimum panel 326");
                        Tap(language);
                    }
                }
                demo.SendMessage("Plan",Site.Empty);
                Expect(Wood()=="Holz","DE");
                Tap(language); Expect(Wood()=="Wood","EN touch");
                Tap(language); Expect(Wood()=="Holz","DE touch");
                Debug.Log("M1 PASS: touch DE-EN-DE");
                var original=camera.transform.position;
                var rotation=camera.transform.rotation;
                Vector2 plot=camera.WorldToScreenPoint(new Vector3(1,0,0));
                var build=area.min+new Vector2(78,34)*scale;
                Tap(build);
                Touch(1,Phase.Began,plot);
                Touch(1,Phase.Moved,plot+Vector2.right*80*scale);
                Touch(1,Phase.Ended,plot+Vector2.right*80*scale);
                Expect(camera.transform.position!=original,"Pan");
                float height=camera.transform.position.y;
                Touch(1,Phase.Began,plot);
                Touch(2,Phase.Began,plot+Vector2.right*50*scale);
                var end=plot+new Vector2(100,50)*scale;
                Touch(2,Phase.Moved,end);
                Touch(2,Phase.Ended,end);
                Touch(1,Phase.Ended,plot);
                Expect(camera.transform.position.y<height && Quaternion.Angle(rotation,camera.transform.rotation)>10,"Pinch and rotate");
                Expect(demo.World.At(Settlement.Id(7,5))==Site.Empty && demo.World.Stock(0)==Data().start[0],"Accidental build");
                Tap(area.min+new Vector2(530,34)*scale);
                Expect(camera.transform.position==original && camera.transform.rotation==rotation,"Overview");
                Debug.Log("M1 PASS: virtual touchscreen pan, pinch, rotation, no accidental build, reset");
            }
            finally { InputSystem.RemoveDevice(device); }
        }
    }
}
