using System;
using System.IO;
using Lumen.Persistence;
using Lumen.Space;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lumen
{
    public sealed partial class ZonePrototype
    {
        public OrbitSimulation Orbit { get; private set; }
        public bool OrbitFirstPerson { get; private set; }
        OrbitView orbitView;
        OrbitSave orbitSave;
        bool orbitPaused,orbitUnfocused,orbitError,orbitClose;
        int targetSite,stickId,lookId;
        float orbitTime,heading,tilt,mapYaw,blend,fromFov,lobbyFov;
        Pose fromPose,lobbyPose;
        Color lobbySky;
        Vector2 stick;

        public bool StartOrbit()
        {
            if(ZoneStarted || coopMenu || Orbit!=null || cam==null) return false;
            try
            {
                var rules=JsonUtility.FromJson<OrbitRules>(Resources.Load<TextAsset>("OrbitM7").text);
                orbitSave=new OrbitSave(rules,new UnityJsonSerializer(),storage,
                    Path.Combine(Application.persistentDataPath,"lumen_orbit"));
                var sim=orbitSave.Load();
                orbitView=new OrbitView(null,sim);
                Orbit=sim;
            }
            catch(Exception e)
            {
                Debug.LogWarning("M7 load: "+e.Message);
                orbitError=true;
                return false;
            }
            lobbyPose=new Pose(cam.transform.position,cam.transform.rotation);
            lobbyFov=cam.fieldOfView;
            lobbySky=cam.backgroundColor;
            cam.backgroundColor=new Color32(9,15,37,255);
            targetSite=Orbit.Live.course<0?Orbit.Live.site:Orbit.Live.course;
            OrbitFirstPerson=orbitError=orbitClose=false;
            orbitTime=mapYaw=0;
            heading=35;
            tilt=12;
            stickId=lookId=-1;
            blend=1;
            SyncOrbitCamera(0);
            return true;
        }

        bool SaveOrbit()
        {
            if(Orbit==null) return true;
            try { orbitSave.Save(Orbit); orbitError=false; }
            catch(Exception e) { Debug.LogWarning("M7 save: "+e.Message); orbitError=true; }
            return !orbitError;
        }

        public bool CloseOrbit()
        {
            if(Orbit==null || !SaveOrbit()) return false;
            orbitView.Dispose();
            Orbit=null;
            orbitView=null;
            orbitSave=null;
            cam.transform.SetPositionAndRotation(lobbyPose.position,lobbyPose.rotation);
            cam.fieldOfView=lobbyFov;
            cam.backgroundColor=lobbySky;
            return true;
        }

        void BlendOrbit()
        {
            fromPose=new Pose(cam.transform.position,cam.transform.rotation);
            fromFov=cam.fieldOfView;
            blend=0;
        }

        public void ToggleOrbitView()
        {
            if(Orbit==null) return;
            BlendOrbit();
            OrbitFirstPerson=!OrbitFirstPerson;
        }

        void SyncOrbitCamera(float dt)
        {
            blend=Mathf.Min(1,blend+dt/.68f);
            float t=Mathf.SmoothStep(0,1,blend);
            orbitView.Sync(OrbitFirstPerson && t>.91f,heading,orbitTime*Orbit.Rules.tickHz);
            var rotation=Quaternion.Euler(OrbitFirstPerson?tilt:55,OrbitFirstPerson?heading:mapYaw,0);
            var focusPoint=orbitClose?orbitView.Location(targetSite):new Vector3(0,0,3);
            var point=OrbitFirstPerson?orbitView.Position+Vector3.up*(Orbit.Live.flying?.54f:1.55f):
                focusPoint-rotation*Vector3.forward*(orbitClose?27:58);
            cam.transform.SetPositionAndRotation(Vector3.Lerp(fromPose.position,point,t),
                Quaternion.Slerp(fromPose.rotation,rotation,t));
            cam.fieldOfView=Mathf.Lerp(fromFov,OrbitFirstPerson?72:53,t);
            orbitView.Cockpit(cam.transform,OrbitFirstPerson && Orbit.Live.flying && blend>=1);
        }

        Rect ThrottleUp => new Rect(W-74,H-220,64,52);
        Rect ThrottleDown => new Rect(W-74,H-162,64,52);
        Vector2 StickCenter => new Vector2(80,H-176);
        bool LookZone(Vector2 p) => p.y>92 && p.y<H-101 && p.x>155 && p.x<W-85;
        void UpdateOrbit()
        {
            if(orbitPaused || orbitUnfocused) return;
            var keys=Keyboard.current;
            float dt=Time.unscaledDeltaTime;
            Vector2 look=Vector2.zero;
            int lift=0;
            stick=Vector2.zero;
            if(keys!=null)
            {
                if(keys.vKey.wasPressedThisFrame || keys.tabKey.wasPressedThisFrame) ToggleOrbitView();
                stick.x=keys.dKey.ReadValue()-keys.aKey.ReadValue();
                stick.y=keys.wKey.ReadValue()-keys.sKey.ReadValue();
                lift=(keys.eKey.isPressed?1:0)-(keys.qKey.isPressed?1:0);
                look=new Vector2(keys.rightArrowKey.ReadValue()-keys.leftArrowKey.ReadValue(),
                    keys.upArrowKey.ReadValue()-keys.downArrowKey.ReadValue())*(110*dt);
            }
            var touch=Touchscreen.current;
            if(touch!=null)
            {
                foreach(var finger in touch.touches)
                {
                    if(!finger.press.isPressed) continue;
                    int id=finger.touchId.ReadValue();
                    Vector2 p=Local(finger.position.ReadValue());
                    Vector2 offset=p-StickCenter;
                    if(finger.press.wasPressedThisFrame)
                    {
                        if(offset.magnitude<71) stickId=id;
                        else if(LookZone(p)) lookId=id;
                        if(id==stickId && offset.magnitude>=71) stickId=-1;
                        if(id==lookId && !LookZone(p)) lookId=-1;
                    }
                    if(id==stickId) stick=new Vector2(offset.x,-offset.y)/47;
                    else if(id==lookId) look+=finger.delta.ReadValue()*(.29f/Scale);
                    else if(ThrottleUp.Contains(p)) lift=1;
                    else if(ThrottleDown.Contains(p)) lift=-1;
                }
            }
            var mouse=Mouse.current;
            if(mouse!=null && mouse.leftButton.isPressed && (touch==null || !touch.primaryTouch.press.isPressed))
            {
                Vector2 p=Local(mouse.position.ReadValue());
                if(LookZone(p)) look+=mouse.delta.ReadValue()*(.26f/Scale);
                else if(ThrottleUp.Contains(p)) lift=1;
                else if(ThrottleDown.Contains(p)) lift=-1;
                else if((p-StickCenter).magnitude<=71)
                    stick=new Vector2(p.x-StickCenter.x,StickCenter.y-p.y)/47;
            }
            if(OrbitFirstPerson)
            {
                heading+=look.x;
                tilt=Mathf.Clamp(tilt-look.y,-70,78);
            }
            else mapYaw+=look.x;
            stick=Vector2.ClampMagnitude(stick,1);
            var v=Quaternion.Euler(0,OrbitFirstPerson?heading:mapYaw,0)*new Vector3(stick.x,0,stick.y);
            float period=1f/Orbit.Rules.tickHz;
            orbitTime+=dt;
            while(orbitTime>=period)
            {
                orbitTime-=period;
                Orbit.Step(Mathf.RoundToInt(v.x*100),Mathf.RoundToInt(v.z*100),Orbit.Live.flying?lift*100:0);
                if(Orbit.Tick%(Orbit.Rules.tickHz*15)==0) SaveOrbit();
            }
            SyncOrbitCamera(dt);
        }
    }
}
