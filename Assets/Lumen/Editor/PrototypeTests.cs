using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Lumen.Simulation;

namespace Lumen.Editor
{
    [InitializeOnLoad]
    public static partial class PrototypeTests
    {
        const string Path="Assets/Scenes/StoneAgePrototype.unity";
        const string Key="Lumen.Testing";
        static PrototypeTests()
        {
            EditorApplication.playModeStateChanged+=State;
        }
        static void Expect(bool ok,string detail)
        {
            if(!ok) throw new InvalidOperationException(detail);
        }
        static Rules Data()=>JsonUtility.FromJson<Rules>(Resources.Load<TextAsset>("StoneAge").text);
        [MenuItem("LUMEN/Test economy")]
        public static void Economy()
        {
            Rules r=Data();
            var s=new Settlement(r);
            int shop=Settlement.Id(7,5),home=Settlement.Id(9,5);
            Expect(s.Build(Site.Workshop,-1)==Result.BadSite && s.Build(Site.Home,0)==Result.BadSite,"Bounds");
            Expect(s.Build(Site.Workshop,shop)==Result.Ok,"Workshop");
            Expect(s.Build(Site.Workshop,shop)==Result.Occupied,"Double build");
            Expect(s.Build(Site.Home,home)==Result.Cost,"Unaffordable");
            int houses=0;
            for(int t=0;t<4000;t++)
            {
                s.Advance();
                if(houses==0 && s.Stock(3)>0 && s.Check(Site.Home,home)==Result.Ok)
                {
                    Expect(s.Build(Site.Home,home)==Result.Ok && s.Build(Site.Home,home)==Result.Occupied,"Repeated spawn");
                    houses++;
                    Expect(s.People.Count==r.initialPeople+r.perHome,"Population");
                }
                for(int i=0;i<4;i++)
                {
                    int total=s.Stock(i)+(i==3?0:s.Remaining(i));
                    foreach(var p in s.People)
                    {
                        total+=p.Cargo(i);
                        Expect(s.At(p.Cell)==Site.Empty,"Blocked lane");
                    }
                    int expected=r.start[i]+(i==3?s.Produced:r.deposits[i])-r.shopCost[i]-houses*r.homeCost[i]-r.recipe[i]*s.Produced;
                    Expect(total==expected && s.Free(i)>=0 && s.Stock(i)+s.Incoming(i)<=r.capacity,"Balance "+i+" at "+t);
                }
            }
            Expect(houses==1 && s.Stock(3)==r.capacity,"End-to-end production");
            var poor=Data(); poor.start[0]=poor.shopCost[0]; poor.deposits[0]=1;
            var limited=new Settlement(poor);
            limited.Build(Site.Workshop,shop);
            for(int i=0;i<1000;i++) limited.Advance();
            Expect(limited.Produced==1,"Missing wood");
            Debug.Log("M1 PASS: construction, transport, 4000 balance ticks, housing, capacity, missing input");
            Boundaries();
        }
        public static void Run()
        {
            try
            {
                Economy();
                Expect(AssetDatabase.LoadAssetAtPath<SceneAsset>(Path)!=null,"Missing M1 scene");
                Expect(Array.Exists(EditorBuildSettings.scenes,s=>s.enabled && s.path==Path),"Missing build scene");
                AndroidProjectCheck.Validate();
                EditorSceneManager.OpenScene(Path);
                SessionState.SetBool(Key+"ok",false);
                SessionState.SetBool(Key,true);
                EditorApplication.delayCall+=EditorApplication.EnterPlaymode;
            }
            catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
        }
        static void State(PlayModeStateChange state)
        {
            if(!SessionState.GetBool(Key,false)) return;
            if(state==PlayModeStateChange.EnteredPlayMode)
                EditorApplication.update+=Watch;
            if(state==PlayModeStateChange.EnteredEditMode)
            {
                SessionState.EraseBool(Key);
                EditorApplication.Exit(SessionState.GetBool(Key+"ok",false)?0:1);
            }
        }
        static void Watch()
        {
            if(Time.time<2) return;
            EditorApplication.update-=Watch;
            SessionState.SetBool(Key+"ok",false);
            try
            {
                var demo=UnityEngine.Object.FindAnyObjectByType<StoneAgePrototype>();
                Expect(demo.World.Tick>=10 && demo.transform.childCount>30,"Scene startup");
                var camera=Camera.main;
                var original=camera.transform.position;
                int tick=demo.World.Tick;
                var figure=demo.transform.Find("Expander 1");
                Vector2 pixel=camera.WorldToScreenPoint(figure.position+Vector3.up*.2f);
                demo.SendMessage("Tap",pixel);
                float scale=Mathf.Min(Screen.safeArea.width/960f,Screen.safeArea.height/450f);
                var origin=Screen.safeArea.min;
                var follow=origin+new Vector2(382,34)*scale;
                demo.SendMessage("Tap",follow);
                demo.SendMessage("Frame");
                Expect(camera.transform.position.y<1 && camera.transform.position.y>0,"Eye camera");
                demo.SendMessage("Tap",follow);
                demo.SendMessage("Frame");
                Expect(camera.transform.position==original && demo.World.Tick==tick,"Camera restore");
                Gestures(demo,camera,scale);
                demo.SendMessage("Tap",origin+new Vector2(78,34)*scale);
                demo.SendMessage("Tap",(Vector2)camera.WorldToScreenPoint(new Vector3(1,0,0)));
                Expect(demo.World.At(Settlement.Id(7,5))==Site.Workshop,"Projected placement");
                if(Array.IndexOf(Environment.GetCommandLineArgs(),"-lumenPreview")>=0)
                    Preview(camera);
                Debug.Log("M1 PASS: worker selection, eye camera, return and placement");
                Debug.Log("M1 PASS: play mode, tick "+demo.World.Tick);
                SessionState.SetBool(Key+"ok",true);
            }
            catch(Exception e){Debug.LogException(e);}
            EditorApplication.ExitPlaymode();
        }
        static void Preview(Camera camera)
        {
            var old=RenderTexture.active;
            var target=RenderTexture.GetTemporary(960,540,24);
            var pixels=new Texture2D(960,540,TextureFormat.RGB24,false);
            try
            {
                camera.targetTexture=target;
                camera.Render();
                RenderTexture.active=target;
                pixels.ReadPixels(new Rect(0,0,960,540),0,0);
                System.IO.File.WriteAllBytes("Logs/StoneAge.png",pixels.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture=null;
                RenderTexture.active=old;
                RenderTexture.ReleaseTemporary(target);
                UnityEngine.Object.Destroy(pixels);
            }
        }
    }
}
