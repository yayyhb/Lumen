using System;
using System.Collections.Generic;
using Lumen.Simulation;
using UnityEngine;

namespace Lumen
{
    public sealed partial class RiverCamp
    {
        [Serializable] public sealed class Line { public string id,de,en; }
        [Serializable] public sealed class Lexicon { public Line[] lines; }
        readonly Dictionary<string,Line> words=new Dictionary<string,Line>();
        GUIStyle textStyle;
        static readonly Color32 Ink=new Color32(23,43,41,240), Paper=new Color32(255,244,215,255),
            Amber=new Color32(255,196,98,255), Mint=new Color32(142,222,193,255),
            Field=new Color32(47,76,69,250);

        void LoadText()
        {
            foreach(var l in JsonUtility.FromJson<Lexicon>(Resources.Load<TextAsset>("RiverPC1-text").text).lines)
            {
                if(string.IsNullOrEmpty(l.en) || string.IsNullOrEmpty(l.de)) throw new ArgumentException(l.id);
                words.Add(l.id,l);
            }
        }
        string T(string key) => English?words[key].en:words[key].de;
        float Scale => Mathf.Min(Screen.width/1280f,Screen.height/720f);
        float W => Screen.width/Scale;
        float H => Screen.height/Scale;
        static void Box(float x,float y,float w,float h,Color color,float radius=8) =>
            GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,0,radius);

        void Text(float x,float y,float w,float h,string title,int size,Color color,bool left=false,bool bold=true)
        {
            textStyle.fontSize=size;
            textStyle.normal.textColor=color;
            textStyle.alignment=left?TextAnchor.MiddleLeft:TextAnchor.MiddleCenter;
            textStyle.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
            GUI.Label(new Rect(x,y,w,h),title,textStyle);
        }

        bool Button(float x,float y,float w,string label,bool highlight=false)
        {
            var r=new Rect(x,y,w,42);
            Box(x,y,w,42,r.Contains(Event.current.mousePosition)?Mint:highlight?Amber:Field);
            Text(x,y,w,42,label,17,highlight || r.Contains(Event.current.mousePosition)?Ink:Paper);
            return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }

        string WorkerStatus => World.WorkerHalted?"holding":World.WorkerJob switch
        {
            CivilianJob.Out=>"out",CivilianJob.Gather=>"gathering",
            CivilianJob.Deliver=>"returning",_=>"idle"
        };

        void Counter(float x,float y,string label,string amount)
        {
            Text(x,y,112,23,label,14,Mint);
            Text(x,y+21,112,33,amount,24,Paper);
        }

        void Beacon(Vector3 location,string title,Color accent)
        {
            var p=eye.WorldToScreenPoint(location);
            if(p.z<=1.5f) return;
            float x=p.x/Scale,y=H-p.y/Scale;
            if(x<85 || x>W-85 || y<125 || y>H-168 || (Mathf.Abs(x-W/2)<82 && Mathf.Abs(y-H/2)<42)) return;
            Box(x-79,y-20,158,34,Ink,17);
            Text(x-75,y-20,150,34,title,15,accent);
            Box(x-4,y+18,8,8,accent,4);
        }

        void DrawWorld()
        {
            bool complete=World.Finished;
            Box(26,24,295,91,Ink,13);
            Box(26,42,4,53,Amber,2);
            Text(46,34,260,23,T("era")+"   /   "+T("valley").ToUpperInvariant(),14,Amber,true);
            Text(46,57,263,31,complete?T("finish"):T(World.Stock==0?"task":"next"),20,Paper,true);
            float unit=251f/World.Rules.capacity;
            for(int i=0;i<World.Rules.capacity;i++)
                Box(46+i*unit,95,unit-4,6,i<World.Stock?Amber:i<World.Stock+World.Incoming?Mint:Field,3);
            Box(W-392,24,366,78,Ink,13);
            Counter(W-382,36,T("timber"),World.Remaining.ToString());
            Counter(W-267,36,T("carry"),(World.Load+World.WorkerLoad).ToString());
            Counter(W-152,36,T("door"),World.Stock+" / "+World.Rules.capacity);
            Box(W-322,109,296,37,Ink,9);
            Text(W-317,109,286,37,T("worker")+"  ·  "+T(WorkerStatus),15,Mint);
            if(World.Stock<2 || World.Load>0 || aim==Target.Timber)
            {
                Beacon(StackPoint+Vector3.up*1.52f,T("timber"),Amber);
                Beacon(DoorPoint+Vector3.up*2.88f,T("door"),Mint);
            }
            float x=W*.5f,y=H*.5f;
            Box(x-5,y-5,10,10,Ink,5);
            Box(x-3,y-3,6,6,aim==Target.None?Paper:Amber,3);
            string prompt=complete?T("hint"):World.Load>0?T("bring"):T("instructions");
            if(aim!=Target.None && !complete)
            {
                var order=aim==Target.Person?ValleyOrder.Delegate:aim==Target.Timber?ValleyOrder.Gather:ValleyOrder.Deposit;
                string site=T(aim==Target.Person?"worker":aim==Target.Timber?"timber":"door");
                string action=T(aim==Target.Person?(World.WorkerHalted?"resume":"give"):aim==Target.Timber?"pick":"drop");
                var check=World.Can(order);
                string reason=check==ValleyResult.Ok?"[E]  "+action:
                    check==ValleyResult.Far && aim==Target.Door?T("front"):T(check.ToString());
                prompt=site+"    /    "+reason;
            }
            if(World.Job==CivilianJob.Gather)
            {
                prompt=T("working");
                Box(x-120,y+37,240,7,Ink,3);
                Box(x-120,y+37,240*(1f-(float)World.GatherLeft/World.Rules.gatherTicks),7,Amber,3);
            }
            if(writeError || Time.unscaledTime<noticeUntil)
            {
                Box(x-265,H-185,530,38,Ink);
                Text(x-260,H-185,520,38,T(writeError?"saveError":notice),16,Amber);
            }
            Box(x-315,H-136,630,49,Ink,15);
            Text(x-308,H-136,616,49,prompt,18,Paper);
            Box(x-475,H-68,950,46,Ink,12);
            string keys="WASD  "+T("walk")+"      E  "+T("action")+"      F  "+T(World.WorkerHalted?"resume":"give")+
                "      C  "+T("stop")+"      TAB  "+T("orders")+"      L  DE / EN";
            Text(x-474,H-68,948,46,keys,16,Mint);
        }

        void DrawOrders()
        {
            float x=W*.5f-313,y=H*.5f-262;
            Box(0,0,W,H,new Color32(7,22,23,126),0);
            Box(x,y,626,524,Ink,18);
            Text(x+30,y+21,330,25,T("valley").ToUpperInvariant()+"   /   "+T("era"),15,Amber,true);
            Text(x+30,y+47,330,43,T("orders"),33,Paper,true);
            if(Button(x+500,y+30,96,English?"DE":"EN")) English=!English;
            Text(x+31,y+91,558,68,T("how"),17,Paper,true,false);
            Counter(x+45,y+167,T("mine"),World.Personal.ToString());
            Counter(x+249,y+167,T("their"),World.Delegated.ToString());
            Counter(x+448,y+167,T("hand"),World.Load.ToString());
            Text(x+30,y+233,566,33,T("worker")+"   /   "+T(WorkerStatus),19,Mint,true);
            bool busy=World.WorkerJob!=CivilianJob.Idle && !World.WorkerHalted;
            if(confirmRestart)
            {
                Text(x+30,y+276,566,46,T("really"),19,Amber);
                if(Button(x+30,y+332,276,T("back"))) confirmRestart=false;
                if(Button(x+320,y+332,276,T("reset"),true)) { NewRound(); return; }
            }
            else
            {
                if(Button(x+30,y+277,566,T(busy?"cancel":World.WorkerHalted?"resume":"give"),true))
                    Order(busy?ValleyOrder.CancelWorker:ValleyOrder.Delegate);
                if(Button(x+30,y+332,276,T("again"))) confirmRestart=true;
                if(Button(x+320,y+332,276,T("quit")) && SaveGame()) Application.Quit();
            }
            Text(x+30,y+382,566,40,T(writeError?"saveError":Time.unscaledTime<noticeUntil?notice:"live"),16,Paper);
            if(Button(x+30,y+441,566,"[Tab]   "+T("close"))) ClosePanel();
        }

        void OnGUI()
        {
            if(words.Count==0 || Scale<=0) return;
            if(textStyle==null) textStyle=new GUIStyle(GUI.skin.label){wordWrap=true,padding=new RectOffset()};
            var before=GUI.matrix;
            GUI.matrix=Matrix4x4.Scale(new Vector3(Scale,Scale,1));
            if(!ready)
            {
                Box(0,0,W,H,Ink);
                Text(0,H/2-50,W,60,T("badSave"),22,Paper);
                if(Button(W/2-100,H/2+34,200,English?"Exit":"Beenden")) Application.Quit();
            }
            else if(PanelOpen) DrawOrders();
            else DrawWorld();
            GUI.matrix=before;
        }
    }
}
