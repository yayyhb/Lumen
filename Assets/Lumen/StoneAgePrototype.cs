using UnityEngine;
using UnityEngine.InputSystem;
using Lumen.Simulation;

namespace Lumen
{
    public sealed class StoneAgePrototype : MonoBehaviour
    {
        public Settlement World {get; private set;}
        Rules rules;
        StoneView view;
        Camera cam;
        int selected=-1, inspected=-1;
        Site plan;
        bool english, eye, drag, moved, multi;
        Vector3 focus=Vector3.back;
        Vector2 start,last,spread;
        float yaw, distance=14, elapsed, noticeEnd;
        Result notice;
        const float Duration=.1f;
        GUIStyle style;
        [System.Serializable]
        sealed class Labels
        {
            public string plot="",full="",needs="",first="",house="",back="",eye="",overview="";
        }
        [System.Serializable]
        sealed class Language
        {
            public string[] names=new string[0], jobs=new string[0], errors=new string[0];
            public string language="",person="",people="";
            public Labels text=new Labels();
        }
        Language de,en;
        Language Locale=>english?en:de;
        Labels Text=>Locale.text;
        string NameOf(int id)=>Locale.names[id];
        float Scale=>Mathf.Min(Screen.safeArea.width/960f,Screen.safeArea.height/450f);
        float W=>Screen.safeArea.width/Scale;
        float H=>Screen.safeArea.height/Scale;
        Rect Button(int i)=>i==4?new Rect(W-74,8,66,42):new Rect(10+153*i,H-58,146,48);
        void Start()
        {
            de=JsonUtility.FromJson<Language>(Resources.Load<TextAsset>("StoneAge-de").text);
            en=JsonUtility.FromJson<Language>(Resources.Load<TextAsset>("StoneAge-en").text);
            foreach(var locale in new[]{de,en})
                if(locale.names.Length!=8 || locale.jobs.Length!=8 || locale.errors.Length!=6 ||
                   string.IsNullOrEmpty(locale.text.eye))
                    throw new System.InvalidOperationException("Incomplete StoneAge locale");
            rules=JsonUtility.FromJson<Rules>(Resources.Load<TextAsset>("StoneAge").text);
            World=new Settlement(rules);
            cam=Camera.main;
            cam.nearClipPlane=.029f;
            cam.clearFlags=CameraClearFlags.SolidColor;
            cam.backgroundColor=new Color(.65f,.85f,.91f);
            view=new StoneView(transform,World);
            view.Sync(World,0,selected);
            Frame();
        }
        void OnDestroy()=>view?.Dispose();
        void Update()
        {
            elapsed+=Time.deltaTime;
            while(elapsed>=Duration){World.Advance();elapsed-=Duration;}
            view.Sync(World,elapsed/Duration,selected);
            InputFrame();
            Frame();
        }
        void Frame()
        {
            cam.fieldOfView=eye?68:53;
            if(eye)
            {
                var a=World.People[selected];
                if(a.Cell!=a.From) facing=Quaternion.LookRotation(StoneView.Point(a.Cell)-StoneView.Point(a.From));
                cam.transform.SetPositionAndRotation(view.Position(selected)+Vector3.up*.36f+facing*Vector3.forward*.14f,facing*Quaternion.Euler(7,0,0));
                return;
            }
            Quaternion rot=Quaternion.Euler(55,yaw,0);
            cam.transform.SetPositionAndRotation(focus-rot*Vector3.forward*distance,rot);
        }
        Quaternion facing=Quaternion.identity;
        void InputFrame()
        {
            var touch=Touchscreen.current;
            if(touch!=null && touch.primaryTouch.press.isPressed)
            {
                var p=touch.primaryTouch.position.ReadValue();
                foreach(var t in touch.touches)
                {
                    if(!t.press.isPressed || t.touchId.ReadValue()==touch.primaryTouch.touchId.ReadValue()) continue;
                    Vector2 v=t.position.ReadValue()-p;
                    if(multi && !eye)
                    {
                        distance=Mathf.Clamp(distance+(spread.magnitude-v.magnitude)/Scale*.024f,4,22);
                        yaw-=Vector2.SignedAngle(spread,v);
                    }
                    spread=v; multi=true; drag=false; return;
                }
                if(!multi) Pointer(p,true);
                return;
            }
            if(multi){multi=false;drag=false;return;}
            var mouse=Mouse.current;
            if(mouse!=null && !eye)
            {
                distance=Mathf.Clamp(distance-mouse.scroll.ReadValue().y*.007f,4,22);
                if(mouse.rightButton.isPressed){yaw+=mouse.delta.ReadValue().x*.24f;drag=false;return;}
            }
            Pointer(mouse==null?last:mouse.position.ReadValue(),mouse!=null && mouse.leftButton.isPressed);
        }
        Vector2 Local(Vector2 p)=>new Vector2(p.x-Screen.safeArea.xMin,Screen.safeArea.yMax-p.y)/Scale;
        void Pointer(Vector2 p,bool down)
        {
            if(!down)
            {
                if(drag && !moved) Tap(start);
                drag=false; return;
            }
            if(!drag){drag=true;start=last=p;moved=false;return;}
            if((p-start).magnitude>6*Scale) moved=true;
            if(moved && !eye && Local(start).y>60 && Local(start).y<H-65)
            {
                var d=(p-last)/Screen.height*distance;
                focus-=Quaternion.Euler(0,yaw,0)*new Vector3(d.x,0,d.y*1.25f);
                focus.x=Mathf.Clamp(focus.x,-6,6); focus.z=Mathf.Clamp(focus.z,-5,5);
            }
            last=p;
        }
        void Plan(Site site){plan=site;view.Highlight(World,site);}
        void Tap(Vector2 p)
        {
            var q=Local(p);
            if(Button(4).Contains(q)){english=!english;return;}
            if(Button(3).Contains(q)){eye=false;focus=Vector3.back;distance=14;yaw=0;Plan(Site.Empty);return;}
            if(Button(2).Contains(q) && selected>=0)
            {
                eye=!eye;Plan(Site.Empty);return;
            }
            if(eye) return;
            for(int i=0;i<2;i++) if(Button(i).Contains(q))
            {
                var kind=i==0?Site.Workshop:Site.Home;
                Plan(plan==kind?Site.Empty:kind); noticeEnd=0;return;
            }
            if(q.y<60 || q.y>H-65 || !Screen.safeArea.Contains(p)) return;
            if(plan==Site.Empty)
            {
                float best=26*Scale; int hit=-1;
                for(int i=0;i<World.People.Count;i++)
                {
                    Vector3 screen=cam.WorldToScreenPoint(view.Position(i)+Vector3.up*.2f);
                    float d=Vector2.Distance(screen,p);
                    if(screen.z>0 && d<best){best=d;hit=i;}
                }
                if(hit>=0){selected=hit;inspected=-1;noticeEnd=0;return;}
            }
            var ray=cam.ScreenPointToRay(p);
            if(!new Plane(Vector3.up,0).Raycast(ray,out var enter)) return;
            var point=ray.GetPoint(enter);
            int x=Mathf.RoundToInt(point.x)+6,z=Mathf.RoundToInt(point.z)+5;
            int id=x<0||x>=13||z<0||z>=11?-1:Settlement.Id(x,z);
            if(plan!=Site.Empty)
            {
                notice=World.Build(plan,id);noticeEnd=Time.time+2;
                if(notice==Result.Ok){view.Add(id,plan);Plan(Site.Empty);}
            }
            else {selected=-1;inspected=id;noticeEnd=0;}
        }
        string Cost(int[] a)
        {
            string s="";
            for(int i=0;i<4;i++) if(a[i]>0) s+=" "+a[i]+" "+NameOf(i);
            return s;
        }
        string Status()
        {
            if(Time.time<noticeEnd) return Locale.errors[(int)notice];
            if(plan!=Site.Empty) return Text.plot+Cost(plan==Site.Home?rules.homeCost:rules.shopCost);
            if(selected>=0) return Locale.person+" "+(selected+1)+" · "+Locale.jobs[(int)World.People[selected].Task];
            if(inspected>=0)
            {
                var site=World.At(inspected);
                int n=(int)site-1;
                if(n>=0 && n<3) return NameOf(n)+" · "+World.Remaining(n);
                if(site==Site.Workshop)
                {
                    if(World.Stock(3)>=rules.capacity) return Text.full;
                    for(int i=0;i<3;i++) if(World.Stock(i)<rules.recipe[i]) return Text.needs+NameOf(i);
                    return Cost(rules.recipe)+" → "+NameOf(3);
                }
                if(n>=0) return NameOf(n);
            }
            return World.Produced==0?Text.first:Text.house;
        }
        void Panel(Rect r,string text,bool active=false,int size=17)
        {
            GUI.color=active?new Color(.97f,.76f,.38f):new Color(.07f,.19f,.19f,.95f);
            GUI.DrawTexture(r,Texture2D.whiteTexture);
            GUI.color=Color.white;
            style.normal.textColor=active?new Color(.1f,.2f,.17f):Color.white;
            style.fontSize=size;
            GUI.Label(r,text,style);
        }
        void OnGUI()
        {
            if(World==null || Event.current.type!=EventType.Repaint) return;
            if(style==null) style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold,wordWrap=true};
            var safe=Screen.safeArea;
            var old=GUI.matrix;
            GUI.matrix=Matrix4x4.TRS(new Vector3(safe.x,Screen.height-safe.yMax,0),Quaternion.identity,Vector3.one*Scale);
            Panel(new Rect(8,8,106,42),"LUMEN",true,21);
            for(int i=0;i<4;i++) Panel(new Rect(120+i*148,8,143,42),NameOf(i)+"  "+World.Free(i)+"/"+rules.capacity,false,15);
            Panel(new Rect(712,8,157,42),Locale.people+"   "+World.People.Count+"/"+rules.limit);
            Panel(Button(4),Locale.language);
            if(!eye)
            {
                Panel(Button(0),NameOf(6),plan==Site.Workshop);
                Panel(Button(1),NameOf(7),plan==Site.Home);
            }
            Panel(Button(2),eye?Text.back:Text.eye,selected>=0);
            Panel(Button(3),Text.overview);
            Panel(new Rect(624,H-58,W-634,48),Status(),false,14);
            GUI.matrix=old;
        }
    }
}
