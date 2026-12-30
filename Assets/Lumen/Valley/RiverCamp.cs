using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Lumen.Simulation;
using Lumen.Progression;
using Lumen.Persistence;

namespace Lumen
{
    public sealed partial class RiverCamp : MonoBehaviour
    {
        public ValleyDelivery World {get; private set;}
        public bool PanelOpen {get; private set;}
        public bool English {get; private set;}
        public bool Suspended => unfocused || background;
        public ISaveStorage StorageOverride {get; set;}
        ValleyView view;
        ValleySave save;
        ResearchGraph graph;
        Camera eye;
        Vector3 last;
        float heading,pitch,accumulator,lastWorker,noticeUntil;
        string notice;
        bool unfocused,background,writeError,confirmRestart,ready;
        int skipLook;
        enum Target { None, Timber, Door, Person }
        Target aim;

        void Start()
        {
            eye=Camera.main;
            eye.fieldOfView=66;
            eye.nearClipPlane=.04f;
            eye.farClipPlane=210;
            eye.clearFlags=CameraClearFlags.SolidColor;
            eye.backgroundColor=new Color32(123,196,211,255);
            var rules=JsonUtility.FromJson<ValleyRules>(Resources.Load<TextAsset>("RiverPC1").text);
            graph=new ResearchGraph(JsonUtility.FromJson<ZoneRules>(Resources.Load<TextAsset>("StoneAgeM2").text).techs);
            if(Application.isBatchMode && StorageOverride==null) StorageOverride=new InMemorySaveStorage();
            var storage=StorageOverride ?? new FileSaveStorage();
            save=new ValleySave(Application.persistentDataPath,storage,new UnityJsonSerializer(),rules,graph);
            LoadText();
            try
            {
                World=save.Load(out var run);
                heading=run?.heading ?? -4;
                pitch=run?.pitch ?? 7;
                English=run?.english ?? false;
            }
            catch(Exception e)
            {
                Debug.LogWarning("PC-1 load: "+e.Message);
                CursorMode(false);
                return;
            }
            view=new ValleyView(transform,eye);
            ready=true;
            ResetPose();
            CursorMode(!Suspended);
        }

        void ResetPose()
        {
            accumulator=0;
            last=Position;
            lastWorker=World.WorkerX*.01f;
            Sync(1);
        }

        bool SaveGame()
        {
            if(!ready) return false;
            try { save.Write(World,heading,pitch,English); writeError=false; }
            catch(Exception e) { writeError=true; Debug.LogWarning("PC-1 save: "+e.Message); }
            return !writeError;
        }

        void NewRound()
        {
            var previous=World;
            float oldYaw=heading,oldPitch=pitch;
            World=new ValleyDelivery(World.Rules,graph);
            heading=-4;
            pitch=7;
            if(!SaveGame()) { World=previous; heading=oldYaw; pitch=oldPitch; return; }
            ClosePanel();
            noticeUntil=0;
            ResetPose();
        }

        void CursorMode(bool locked)
        {
            skipLook=2;
            if(Application.isBatchMode) return;
            Cursor.lockState=locked?CursorLockMode.Locked:CursorLockMode.None;
            Cursor.visible=!locked;
        }

        void FocusTransition(bool wasSuspended)
        {
            if(!ready || wasSuspended==Suspended) return;
            if(Suspended) SaveGame();
            CursorMode(!Suspended && !PanelOpen);
            skipFrame=true;
        }

        bool skipFrame;
        void OnApplicationFocus(bool focus)
        {
            bool old=Suspended;
            unfocused=!focus;
            FocusTransition(old);
        }

        void OnApplicationPause(bool paused)
        {
            bool old=Suspended;
            background=paused;
            FocusTransition(old);
        }

        void OnApplicationQuit() => SaveGame();
        void OnDestroy()
        {
            view?.Dispose();
            CursorMode(false);
        }

        void ClosePanel()
        {
            PanelOpen=false;
            confirmRestart=false;
            CursorMode(!Suspended);
        }

        void Say(string key)
        {
            notice=key;
            noticeUntil=Time.unscaledTime+2.25f;
        }

        void Order(ValleyOrder order)
        {
            var result=World.Execute(order);
            if(result!=ValleyResult.Ok) Say(result.ToString());
            else
            {
                Say(order==ValleyOrder.CancelWorker && World.WorkerHalted?"Held":order.ToString());
                SaveGame();
            }
        }

        Vector3 Position => new Vector3(World.X*.01f,1.63f,World.Z*.01f);
        static readonly Vector3 StackPoint=new Vector3(-3.7f,.98f,5.3f);
        static readonly Vector3 DoorPoint=new Vector3(3.7f,1.13f,5.3f);
        Vector3 WorkerPoint => new Vector3(World.WorkerX*.01f,1.04f,3.6f);

        Target LookAtTarget()
        {
            var ray=new Ray(Position,Quaternion.Euler(pitch,heading,0)*Vector3.forward);
            float nearest=30;
            Target target=Target.None;
            void Hit(Target t,Vector3 center,Vector3 size)
            {
                if(new Bounds(center,size).IntersectRay(ray,out float distance) && distance<nearest)
                {
                    nearest=distance;
                    target=t;
                }
            }
            Hit(Target.Timber,StackPoint,new Vector3(2.6f,2.1f,1.68f));
            Hit(Target.Door,DoorPoint+Vector3.forward*1.03f,new Vector3(3.55f,2.67f,3.75f));
            if(World.Load==0) Hit(Target.Person,WorkerPoint,new Vector3(.84f,1.85f,.74f));
            return target;
        }

        void Update() => InputFrame(Time.unscaledDeltaTime);

        [Flags] enum Actions { None=0, Menu=1, Language=2, Delegate=4, Cancel=8, Interact=16 }
        Actions held;

        Actions ReadActions(Keyboard k,Mouse mouse)
        {
            Actions current=Actions.None,pressed=Actions.None;
            void Read(UnityEngine.InputSystem.Controls.ButtonControl button,Actions action)
            {
                if(button==null) return;
                if(button.isPressed) current|=action;
                else if(button.wasPressedThisFrame) pressed|=action; // short tap between frames
            }
            Read(k?.tabKey,Actions.Menu);
            Read(k?.escapeKey,Actions.Menu);
            Read(k?.lKey,Actions.Language);
            Read(k?.fKey,Actions.Delegate);
            Read(k?.cKey,Actions.Cancel);
            Read(k?.eKey,Actions.Interact);
            Read(mouse?.leftButton,Actions.Interact);
            pressed=(pressed|current)&~held;
            held=current;
            return pressed;
        }

        void InputFrame(float dt)
        {
            if(!ready || Suspended) return;
            var k=Keyboard.current;
            var mouse=Mouse.current;
            var actions=ReadActions(k,mouse);
            if(skipFrame) { skipFrame=false; return; }
            bool toggle=(actions&Actions.Menu)!=0;
            if(toggle)
            {
                if(PanelOpen) ClosePanel();
                else { PanelOpen=true; CursorMode(false); }
            }
            if((actions&Actions.Language)!=0) English=!English;
            Vector3 input=Vector3.zero;
            if(!PanelOpen && !toggle)
            {
                if(skipLook>0) skipLook--;
                else
                {
                    if(mouse!=null)
                    {
                        Vector2 delta=mouse.delta.ReadValue()*.115f;
                        heading=(heading+delta.x)%360;
                        pitch=Mathf.Clamp(pitch-delta.y,-75,78);
                    }
                    if(k!=null)
                    {
                        heading=(heading+(k.rightArrowKey.ReadValue()-k.leftArrowKey.ReadValue())*105*dt)%360;
                        pitch=Mathf.Clamp(pitch+(k.downArrowKey.ReadValue()-k.upArrowKey.ReadValue())*85*dt,-75,78);
                    }
                    aim=LookAtTarget();
                    if((actions&Actions.Delegate)!=0) Order(ValleyOrder.Delegate);
                    else if((actions&Actions.Cancel)!=0)
                        Order(World.Job==CivilianJob.Gather?ValleyOrder.CancelPersonal:ValleyOrder.CancelWorker);
                    else if((actions&Actions.Interact)!=0)
                    {
                        if(aim==Target.None) Say("Aim");
                        else Order(aim==Target.Timber?ValleyOrder.Gather:aim==Target.Door?ValleyOrder.Deposit:ValleyOrder.Delegate);
                    }
                }
                if(k!=null)
                    input=Quaternion.Euler(0,heading,0)*new Vector3(k.dKey.ReadValue()-k.aKey.ReadValue(),0,k.wKey.ReadValue()-k.sKey.ReadValue()).normalized;
            }

            float period=1f/World.Rules.tickHz;
            accumulator+=dt;
            while(accumulator>=period)
            {
                last=Position;
                lastWorker=World.WorkerX*.01f;
                int before=World.Stock,load=World.Load;
                var result=World.Step(Mathf.RoundToInt(input.x*100),Mathf.RoundToInt(input.z*100));
                accumulator-=period;
                if(result!=ValleyResult.Ok) Say(result.ToString());
                if(load!=World.Load) Say("Picked");
                if(before!=World.Stock) Say("Delivered");
                if(before!=World.Stock || load!=World.Load || World.Tick%(15*World.Rules.tickHz)==0) SaveGame();
            }
            Sync(dt);
        }

        void Sync(float dt)
        {
            float t=accumulator*World.Rules.tickHz;
            eye.transform.SetPositionAndRotation(Vector3.Lerp(last,Position,t),Quaternion.Euler(pitch,heading,0));
            view.Sync(World,Mathf.Lerp(lastWorker,World.WorkerX*.01f,t),(World.Tick+t)/World.Rules.tickHz,dt);
            aim=LookAtTarget();
        }
    }
}
