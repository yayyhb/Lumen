using Lumen.Campaign;
using UnityEngine;
using Model=Lumen.Space.OrbitMesh;
using static Lumen.FrontArt;

namespace Lumen
{
    public sealed partial class FrontView
    {
        readonly System.Collections.Generic.Dictionary<int,Transform> kin=new System.Collections.Generic.Dictionary<int,Transform>();
        Transform elder,heirMarker;
        int markedId=-1;
        string markedName;
        void SyncChild(Dynasty dynasty,Successor child,bool chosen)
        {
            if(!kin.TryGetValue(child.id,out var model))
            {
                model=Shape("Child "+child.name,Make(LeaderStudio.ModelFor(child.look)),Point(child.cell));
                kin.Add(child.id,model);
            }
            if(chosen && markedId!=child.id)
            {
                if(heirMarker==null)
                {
                    var ring=new Model();
                    ring.Ring(0,.053f,0,.62f,.052f,Gold);
                    heirMarker=Shape("Heir marker",Make(ring),model.position);
                }
                if(kin.TryGetValue(markedId,out var last)) last.name="Child "+markedName;
                model.name="Heir "+child.name;
                heirMarker.position=model.position;
                markedId=child.id;
                markedName=child.name;
            }
            model.localScale=Vector3.one*(dynasty.IsGrowing(child)?.64f:.91f+.017f*child.look.height);
            var direction=Feet(run)-model.position;
            if(direction.sqrMagnitude>.01f) model.rotation=Quaternion.LookRotation(direction);
        }
        int boxes=-1;

        public void SyncFamily(Dynasty dynasty)
        {
            if(dynasty.Visiting)
            {
                foreach(var priorVisit in dynasty.History)
                    if(priorVisit.region==0)
                        foreach(var resident in priorVisit.children)
                            if(resident.id!=priorVisit.after) SyncChild(dynasty,resident,false);
                return;
            }
            if(elder==null && dynasty.Elder is Succession prior)
            {
                var body=LeaderStudio.ModelFor(prior.appearance);
                body.Ring(0,.053f,0,.62f,.052f,0x68BFAA);
                elder=Shape("Family "+prior.from,Make(body),Point(prior.homeCell));
                elder.localScale=Vector3.one*(.91f+.017f*prior.appearance.height);
                elder.rotation=Quaternion.Euler(0,160,0);
            }
            var heir=dynasty.Heir;
            for(int i=0;i<dynasty.Children.Count;i++)
            {
                var child=dynasty.Children[i];
                SyncChild(dynasty,child,child.id==heir?.id);
            }
            for(int i=0;i<dynasty.History.Count;i++)
            {
                var branch=dynasty.History[i];
                if(branch.region!=dynasty.Region) continue;
                foreach(var child in branch.children)
                    if(child.id!=branch.after) SyncChild(dynasty,child,false);
            }
            if(boxes==dynasty.Parcels.Count) return;
            boxes=dynasty.Parcels.Count;
            foreach(var b in dynasty.Parcels)
            {
                var m=new Model();
                m.Box(0,.19f,0,.57f,.37f,.4f,0x854F2F);
                for(int s=-1;s<2;s+=2) m.Box(s*.18f,.19f,0,.062f,.39f,.42f,Gold);
                m.Ring(0,.042f,0,.64f,.052f,Gold);
                Shape("Cargo",Make(m),P(b.x*.01f-36,0,b.z*.01f-21-run.Zone.Valley.Offset*3));
            }
        }
    }
}
