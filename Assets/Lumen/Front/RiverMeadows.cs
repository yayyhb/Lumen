using Lumen.Simulation;
using UnityEngine;

namespace Lumen
{
    public sealed partial class FrontView
    {
        MeshRenderer[] meadows;
        readonly System.Collections.Generic.List<MeshFilter> groves=new System.Collections.Generic.List<MeshFilter>();
        GameObject gravel;
        public bool RichDetail { get; private set; }=true;

        public void SetDetail(bool rich)
        {
            if(gravel==null || RichDetail==rich) return;
            RichDetail=rich;
            gravel.SetActive(rich);
            foreach(var tree in groves) tree.sharedMesh=GroveMesh(rich);
            UpdateMeadows();
        }

        Mesh GroveMesh(bool rich)=>Cached(rich?5101:5100,()=>RiverFlora.Grove(17,rich));
        Texture2D shade;
        byte[] shadowPixels,canopy;
        int shadeTick=-1;

        void CreateMeadows()
        {
            gravel=Shape("River gravel",Make(run.Zone.Valley.Highland?new Lumen.Space.OrbitMesh():RiverFlora.Shallows()),Vector3.zero).gameObject;
            foreach(var d in run.Zone.Deposits)
                if(d.ResourceIndex==1) AddGrove(d.Cell);
            foreach(int rock in run.Zone.Rocks) AddGrove(rock);
            void AddGrove(int cell)
            {
                var tree=Shape("Canopy",GroveMesh(true),Point(cell));
                tree.localRotation=Quaternion.Euler(0,90*(cell%4),0);
                tree.GetComponent<MeshRenderer>().sharedMaterial=riverMaterial;
                groves.Add(tree.GetComponent<MeshFilter>());
            }
            meadows=new MeshRenderer[RiverFlora.Columns*Mathf.CeilToInt(run.Zone.MapHeight*3/16.5f)];
            for(int i=0;i<meadows.Length;i++)
            {
                var patch=RiverFlora.Meadow(i%RiverFlora.Columns,i/RiverFlora.Columns,run.Zone.Valley);
                var renderer=Shape("Wildflower meadow",Make(patch),Vector3.zero).GetComponent<MeshRenderer>();
                renderer.sharedMaterial=riverMaterial;
                meadows[i]=renderer;
            }
            shade=new Texture2D(Footpaths.Width,run.Zone.Trails.PixelHeight,TextureFormat.R8,false,true)
                {wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};
            riverMaterial.SetTexture("_Shade",shade);
            shadowPixels=new byte[Footpaths.Width*run.Zone.Trails.PixelHeight];
            canopy=new byte[run.Zone.MapCells];
        }

        // Soft contact and canopy shadows. Only rebuild when a visible source or building changes.
        void UpdateMeadows()
        {
            var position=Feet(run);
            foreach(var renderer in meadows)
            {
                bool near=RichDetail && (renderer.bounds.center-position).sqrMagnitude<40*40;
                if(renderer.enabled!=near) renderer.enabled=near;
            }
            var zone=run.Zone;
            if(shadeTick==zone.Tick) return;
            bool dirty=shadeTick<0;
            shadeTick=zone.Tick;
            void Set(int cell,int level)
            {
                if(canopy[cell]==level) return;
                canopy[cell]=(byte)level;
                dirty=true;
            }
            foreach(var d in zone.Deposits)
            {
                int level=d.ResourceIndex==0?Mathf.CeilToInt(3f*d.Remaining/zone.Rules.depositAmounts[0]):1;
                Set(d.Cell,run.Visible(d.Cell)?level:0);
            }
            foreach(var b in zone.Buildings)
                Set(b.Cell,b.Owner==FactionId.Player || run.Visible(b.Cell)?4:0);
            if(!dirty) return;
            System.Array.Clear(shadowPixels,0,shadowPixels.Length);
            for(int i=0;i<canopy.Length;i++)
            {
                if(canopy[i]==0) continue;
                var p=Point(i);
                Shadow(p.x,p.z,1.9f,1.65f,221);
                if(canopy[i]>=2) Shadow(p.x+1.4f,p.z+1.16f,2.4f,1.87f,184);
                if(canopy[i]==3) Shadow(p.x+2.25f,p.z+1.51f,2.3f,1.94f,159);
            }
            foreach(int rock in zone.Rocks) Shadow(Point(rock).x,Point(rock).z,1.85f,1.7f,211);
            foreach(var tree in groves)
            {
                var p=tree.transform.position;
                Shadow(p.x+.7f,p.z+.4f,3.8f,3.3f,201);
                Shadow(p.x+2.7f,p.z+1.6f,2.4f,2.4f,135);
            }
            if(!zone.Valley.Highland)
            foreach(int x in RiverLandscape.Willows)
                for(int side=-1;side<=1;side+=2)
                    Shadow(x+side*1.07f+1.24f,27+side*4+1.05f,3.8f,2.52f,174);
            if(!zone.Valley.Highland) for(int i=0;i<3;i++) Shadow(3*(zone.Valley.Crossing(i)-12)+.4f,27,2.35f,6.52f,221);
            shade.SetPixelData(shadowPixels,0);
            shade.Apply(false);
        }

        void Shadow(float x,float z,float rx,float rz,int power)
        {
            const float scale=Footpaths.Samples/3f;
            float cx=(x+37.5f)*scale-.5f,cz=(z+22.5f+run.Zone.Valley.Offset*3)*scale-.5f;
            rx*=scale; rz*=scale;
            int x0=Mathf.Max(0,Mathf.FloorToInt(cx-rx)),x1=Mathf.Min(Footpaths.Width-1,Mathf.CeilToInt(cx+rx));
            int z0=Mathf.Max(0,Mathf.FloorToInt(cz-rz)),z1=Mathf.Min(run.Zone.Trails.PixelHeight-1,Mathf.CeilToInt(cz+rz));
            for(int v=z0;v<=z1;v++)
            for(int u=x0;u<=x1;u++)
            {
                float dx=(u-cx)/rx,dz=(v-cz)/rz;
                float weight=Mathf.Clamp01((1-dx*dx-dz*dz)*1.6f);
                int i=v*Footpaths.Width+u;
                shadowPixels[i]=(byte)Mathf.Max(shadowPixels[i],weight*power);
            }
        }
    }
}
