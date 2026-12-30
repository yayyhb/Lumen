using Lumen.Campaign;
using UnityEngine;
using Model=Lumen.Space.OrbitMesh;
using static Lumen.FrontArt;

namespace Lumen
{
    public sealed partial class FrontView
    {
        Transform successor;
        int boxes=-1;

        public void SyncFamily(Dynasty dynasty)
        {
            var heir=dynasty.Heir;
            if(heir!=null && successor==null)
            {
                var body=LeaderStudio.ModelFor(heir.look);
                body.Ring(0,.053f,0,.62f,.052f,Gold);
                successor=Shape("Heir "+heir.name,Make(body),Point(heir.cell));
                successor.localScale=Vector3.one*(.91f+.017f*heir.look.height);
            }
            if(successor!=null)
            {
                successor.gameObject.SetActive(heir!=null);
                var direction=Feet(run)-successor.position;
                if(direction.sqrMagnitude>.01f) successor.rotation=Quaternion.LookRotation(direction);
            }
            if(boxes==dynasty.Parcels.Count) return;
            boxes=dynasty.Parcels.Count;
            foreach(var b in dynasty.Parcels)
            {
                var m=new Model();
                m.Box(0,.19f,0,.57f,.37f,.4f,0x854F2F);
                for(int s=-1;s<2;s+=2) m.Box(s*.18f,.19f,0,.062f,.39f,.42f,Gold);
                m.Ring(0,.042f,0,.64f,.052f,Gold);
                Shape("Cargo",Make(m),P(b.x*.01f-36,0,b.z*.01f-21));
            }
        }
    }
}
