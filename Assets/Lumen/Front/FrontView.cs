using System.Collections.Generic;
using Lumen.Simulation;
using UnityEngine;
using Model=Lumen.Space.OrbitMesh;
using static Lumen.FrontArt;

namespace Lumen
{
    public sealed partial class FrontView : System.IDisposable
    {
        readonly Transform root,ghost,held,marker,gear;
        readonly Material mat;
        readonly Material riverMaterial;
        readonly Texture2D wear;
        int trailRevision=-1;
        readonly List<Mesh> owned=new List<Mesh>();
        readonly Dictionary<int,Mesh> designs=new Dictionary<int,Mesh>();
        readonly Dictionary<int,Transform> sites=new Dictionary<int,Transform>();
        readonly Dictionary<int,Transform> sources=new Dictionary<int,Transform>();
        readonly Dictionary<int,Body> actors=new Dictionary<int,Body>();
        FrontRun run;
        public void Follow(FrontRun next)
        {
            run=next;
            foreach(var pair in actors)
                if(run.Zone.CivilianById(pair.Key)==null && run.Zone.FighterById(pair.Key)==null)
                    pair.Value.main.gameObject.SetActive(false);
            foreach(var pair in sites)
                if(run.Zone.BuildingById(pair.Key)==null) pair.Value.gameObject.SetActive(false);
        }
        readonly Transform[] flags;
        readonly Mesh leg,ring;
        public Vector3 Point(int cell)
        {
            var p=P((ZoneSimulation.CellX(cell)-12)*3,0,(ZoneSimulation.CellZ(cell)-7-run.Zone.Valley.Offset)*3);
            return run.Zone.Trails==null?p:RiverLandscape.OnGround(p,run.Zone.Valley);
        }
        public static Vector3 Feet(FrontRun world)
        {
            var p=P(world.X*.01f-36,0,world.Z*.01f-21-world.Zone.Valley.Offset*3);
            return world.Zone.Trails==null?p:RiverLandscape.OnGround(p,world.Zone.Valley);
        }
        public static Vector3 Offset(int id) => P(((id*7)%5-2)*.195f,0,((id*11)%7-3)*.108f);

        sealed class Body
        {
            public Villager resident;
            public Transform main,left,right,load,selected;
        }

        Mesh Make(Model m)
        {
            Mesh mesh=m.Finish("Valley");
            owned.Add(mesh);
            return mesh;
        }

        Mesh Cached(int key,System.Func<Model> make)
        {
            if(!designs.TryGetValue(key,out var result)) designs[key]=result=Make(make());
            return result;
        }

        Transform Shape(string name,Mesh mesh,Vector3 position,Transform parent=null)
        {
            var obj=new GameObject(name);
            obj.transform.SetParent(parent==null?root:parent,false);
            obj.transform.localPosition=position;
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;
            obj.AddComponent<MeshRenderer>().sharedMaterial=mat;
            return obj.transform;
        }

        readonly bool nile;
        public FrontView(Transform owner,Camera eye,FrontRun world,bool highland=false)
        {
            root=new GameObject("PC2 Valley").transform;
            root.SetParent(owner,false);
            run=world;
            mat=new Material(Resources.Load<Shader>("RiverPC1"));
            nile=world.Zone.Rules.Metalwork!=null;
            flags=new Transform[world.Zone.Sectors.Count];
            if(world.Zone.Rules.RiverCrossing)
            {
                wear=new Texture2D(Footpaths.Width,run.Zone.Trails.PixelHeight,TextureFormat.R8,false,true)
                    {wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};
                riverMaterial=new Material(Resources.Load<Shader>("RiverPaths"));
                riverMaterial.SetTexture("_Wear",wear);
                riverMaterial.SetVector("_Valley",new Vector4(22.5f+3*run.Zone.Valley.Offset,3*run.Zone.MapHeight,0,0));
                Shape("Three crossings",Make(RiverLandscape.Create(run.Zone.Valley)),Vector3.zero)
                    .GetComponent<MeshRenderer>().sharedMaterial=riverMaterial;
                CreateMeadows();
            }
            else Shape(nile?"Nile":highland?"Highland":"Valley",Make(nile?NileArt.Landscape():Landscape(highland)),Vector3.zero);
            foreach(var d in run.Zone.Deposits)
            {
                bool wood=riverMaterial!=null && d.ResourceIndex==0;
                var resource=Shape("Resource",riverMaterial!=null?null:Cached(50+d.ResourceIndex,()=>Deposit(d.ResourceIndex,nile)),Point(d.Cell));
                if(wood) resource.GetComponent<MeshRenderer>().sharedMaterial=riverMaterial;
                sources.Add(d.Cell,resource);
            }
            foreach(int rock in run.Zone.Rocks) Shape("Boulder",Cached(51,()=>Deposit(1)),Point(rock));
            var pole=new Model();
            pole.Drum(0,0,0,.048f,.047f,1.76f,0x68412C);
            pole.Box(.26f,1.53f,0,.5f,.39f,.04f,Gold);
            var mesh=Make(pole);
            foreach(var sec in run.Zone.Sectors) flags[sec.Id]=Shape("Sector",mesh,Point(sec.CenterCell)+P(.78f,0,.83f));
            var selection=new Model();
            selection.Ring(0,.067f,0,.67f,.081f,Gold,20);
            ring=Make(selection);
            marker=Shape("Order",ring,Vector3.zero);
            marker.localScale=P(1.7f,1,1.7f);
            marker.gameObject.SetActive(false);
            ghost=Shape("Preview",null,Vector3.zero);
            ghost.gameObject.SetActive(false);
            var foot=new Model();
            foot.Drum(0,-.55f,0,.084f,.12f,.56f,0x74432C);
            foot.Box(0,-.575f,.044f,.19f,.14f,.29f,0x52342A);
            leg=Make(foot);
            gear=new GameObject("Equipment").transform;
            gear.SetParent(eye.transform,false);
            held=Shape("Hands",null,P(.29f,-.21f,.55f),gear);
            held.gameObject.SetActive(false);
        }

        public void RoadPreview(bool active,int dx,int dz)
        {
            if(riverMaterial==null) return;
            Vector3 p=Feet(run);
            riverMaterial.SetVector("_Plan",new Vector4(p.x,p.z,dx*.01f,dz*.01f));
            riverMaterial.SetFloat("_Preview",!active?0:run.CheckRoad(dx,dz)==ZoneResult.Ok?1:-1);
        }

        public void Waypoint(int cell)
        {
            marker.gameObject.SetActive(cell>=0);
            if(cell>=0) marker.position=Point(cell);
        }

        public void ShowWorld(bool show)
        {
            root.gameObject.SetActive(show);
            if(!show) { held.gameObject.SetActive(false); HideHarvest(); }
        }

        static Model Item(int item)
        {
            if(item==0) return ValleyView.Log(.79f,.118f);
            var m=new Model();
            if(item==4 || item==5)
            {
                int shade=item==4?0xAB512E:0x6887A3,top=item==4?0xFCAD66:0xCBEBF4;
                m.Drum(0,-.10f,0,.148f,.174f,.13f,shade,6);
                m.Drum(0,.03f,0,.174f,.102f,.092f,top,6);
                return m;
            }
            if(item==1 || item==2)
                m.Globe(0,0,0,.17f,new[]{0x805038,item==1?0x899391:0xBD4731,item==1?0xB6C5BF:0xFCB546},8);
            else
            {
                m.Drum(0,-.43f,0,.034f,.032f,.87f,0x865539);
                m.Drum(0,.25f,0,.047f,.047f,.12f,Gold);
                m.Drum(0,.36f,0,.072f,0,.29f,0xA8B9B6,6);
            }
            return m;
        }

        void Change(Transform t,int id,System.Func<Model> factory)
        {
            var filter=t.GetComponent<MeshFilter>();
            if(filter.sharedMesh==null || !designs.TryGetValue(id,out var mesh) || filter.sharedMesh!=mesh)
                filter.sharedMesh=Cached(id,factory);
        }

        void Actor(int id,FactionId owner,int from,int cell,float t,int type,int cargo,bool active,bool selected)
        {
            bool shown=active && (owner==FactionId.Player || run.Visible(cell));
            if(!actors.TryGetValue(id,out var b))
            {
                if(!shown) return;
                int color=owner==FactionId.Player?Teal:Red;
                int variant=run.HasPeople && type==0?id%15:-1;
                int key=variant<0?100+(int)owner*10+type:400+20*(int)owner+variant;
                var mesh=Cached(key,()=>Person(color,type!=0,type==2,variant));
                var main=Shape("Expander",mesh,Point(cell));
                b=new Body{main=main,left=Shape("L",leg,P(-.14f,.65f,0),main),
                    right=Shape("R",leg,P(.14f,.65f,0),main),load=Shape("Load",null,P(0,.98f,.38f),main),
                    selected=Shape("Selection",ring,Vector3.zero,main)};
                actors.Add(id,b);
                main.localRotation=Quaternion.Euler(0,180,0);
            }
            b.main.gameObject.SetActive(shown);
            if(!shown) return;
            Vector3 a=Point(from),end=Point(cell);
            b.main.position=Vector3.Lerp(a,end,t)+Offset(id);
            if(run.Zone.Trails!=null) b.main.position=RiverLandscape.OnGround(b.main.position,run.Zone.Valley);
            if(cell!=from) b.main.rotation=Quaternion.LookRotation(P(end.x-a.x,0,end.z-a.z));
            float swing=cell==from?0:Mathf.Sin(t*2*Mathf.PI)*28;
            b.left.localRotation=Quaternion.Euler(swing,0,0);
            b.right.localRotation=Quaternion.Euler(-swing,0,0);
            b.selected.gameObject.SetActive(selected);
            b.load.gameObject.SetActive(cargo>=0);
            if(cargo>=0)
            {
                Change(b.load,200+cargo,()=>Item(cargo));
                b.load.localRotation=Quaternion.Euler(0,90,0);
            }
        }

        public Vector3 ActorPoint(int id) => actors[id].main.position;

        Model Equipped(int hand)
        {
            if(hand==2 && riverMaterial!=null) return FoodArt.Basket(true,run.FoodCargo);
            if(hand>=9)
            {
                int tone=LeaderStudio.Skin[run.SkinTone];
                return hand==9?FoodArt.Picking(tone):hand==10?FoodArt.Spear(tone):FoodArt.Bow(tone);
            }
            if(hand==7 || hand==8) return HarvestArt.Tool(hand==7,LeaderStudio.Skin[run.SkinTone]);
            var m=hand==6?ConstructionArt.Mallet():Item(hand);
            if((hand!=3 && hand!=6) || !run.HasPeople) return m;
            int skin=LeaderStudio.Skin[run.SkinTone];
            m.Globe(0,.14f,0,.068f,new[]{skin,skin,skin,skin},12);
            for(int j=0;j<4;j++) m.Box(-.018f,.098f+j*.026f,-.036f,.105f,.023f,.048f,skin,9);
            ValleyView.Beam(m,P(.013f,.14f,.008f),P(.077f,.021f,-.124f),.058f,skin);
            ValleyView.Beam(m,P(.055f,.072f,-.082f),P(.164f,-.11f,-.21f),.071f,LeaderStudio.Cloth[run.Sleeve]);
            ValleyView.Beam(m,P(.049f,.077f,-.076f),P(.061f,.055f,-.094f),.072f,Gold);
            return m;
        }

        int previewKey=-1;
        Transform bench;
        public void Sync(float fraction,BuildingKind kind,int site,bool allowed,HashSet<int> selected,int worker)
        {
            var s=run.Zone;
            if(wear!=null && trailRevision!=s.Trails.Revision)
            {
                wear.SetPixelData(s.Trails.Visible,0);
                wear.Apply(false);
                trailRevision=s.Trails.Revision;
            }
            if(run.BenchStore>0 && bench==null)
            {
                var seat=new Model();
                for(int i=-1;i<=1;i+=2)
                {
                    seat.Box(i*.52f,.2f,0,.24f,.4f,.43f,0x818585);
                    seat.Box(i*.52f,.67f,.18f,.08f,.6f,.08f,0x764624);
                }
                seat.Box(0,.44f,0,1.58f,.12f,.53f,0xC68A49);
                seat.Box(0,.85f,.18f,1.58f,.19f,.09f,0xB3773E);
                seat.Box(0,.85f,.12f,.11f,.11f,.02f,Gold,0,45);
                bench=Shape("Bench",Make(seat),Point(s.BuildingById(run.BenchStore).Cell)+P(1.03f,0,-1.7f));
            }
            if(bench!=null)
            {
                var store=s.BuildingById(run.BenchStore);
                bench.gameObject.SetActive(store!=null && (store.Owner==FactionId.Player || run.Visible(store.Cell)));
                if(store!=null) bench.position=Point(store.Cell)+P(1.03f,0,-1.7f);
            }
            foreach(var d in s.Deposits)
            {
                var source=sources[d.Cell];
                bool wasVisible=source.gameObject.activeSelf;
                bool visible=run.Visible(d.Cell) && (d.Remaining>0 || s.Trails!=null);
                source.gameObject.SetActive(visible);
                if(visible && s.Trails!=null)
                {
                    int item=d.ResourceIndex;
                    int stage=Depletion(d,s.Rules);
                    if(item==2)
                    {
                        ShowFood(source,d,stage,s.Tick+fraction);
                        continue;
                    }
                    int key=900+10*item+stage;
                    int variant=d.Cell%5;
                    if(item==0) key=1000+variant*4+stage;
                    if(!designs.TryGetValue(key,out var model))
                        designs[key]=model=Make(item==0?RiverFlora.Timber(stage,variant):
                            item==1?RiverFlora.Quarry(stage):Deposit(item,false,stage));
                    var filter=source.GetComponent<MeshFilter>();
                    if(item==0 && stage>0 && wasVisible && filter.sharedMesh!=null && filter.sharedMesh!=model &&
                        designs.TryGetValue(key-1,out var prior) && prior==filter.sharedMesh)
                        StartFall(source,d.Cell,stage-1,variant,s.Tick+fraction);
                    if(filter.sharedMesh!=model) filter.sharedMesh=model;
                }
            }
            foreach(var b in s.Buildings)
            {
                bool show=b.Owner==FactionId.Player || run.Visible(b.Cell);
                if(!sites.TryGetValue(b.Id,out var model))
                {
                    if(!show) continue;
                    sites.Add(b.Id,model=Shape("Building",null,Point(b.Cell)));
                }
                model.gameObject.SetActive(show);
                if(show && b.UnderConstruction)
                {
                    int stage=s.ConstructionStage(b);
                    Change(model,3100+stage+(int)b.Owner*10+(int)b.Kind*100,()=>ConstructionArt.Site(b.Kind,stage,b.Owner==FactionId.Player?Teal:Red));
                }
                else if(show)
                    Change(model,(int)b.Kind+10*(int)b.Owner,()=>
                    {
                        var house=Building(b.Kind,b.Owner==FactionId.Player?Teal:Red,false,nile,s.Trails!=null);
                        if(s.Valley.Highland)
                        {
                            for(int side=-1;side<=1;side+=2)
                            for(int layer=0;layer<3;layer++)
                            for(int block=-2;block<=2;block++)
                                house.Box(side*1.22f,.11f+layer*.23f,block*.52f,.34f,.22f,.51f,
                                    (block+layer)%2==0?0x716966:0xA69B85);
                        }
                        return house;
                    });
            }
            if(riverMaterial!=null) { UpdateMeadows(); AnimateFalls(s.Tick+fraction); }
            foreach(var sec in s.Sectors)
            {
                var flag=flags[sec.Id];
                if(s.Borders) { flag.gameObject.SetActive(false); continue; }
                bool visible=run.Visible(sec.CenterCell);
                flag.gameObject.SetActive(visible);
                if(!visible || s.Trails==null) continue;
                var pending=sec.PendingOutpost;
                bool reserved=pending!=null && (pending.Owner==FactionId.Player || run.Visible(pending.Cell));
                var owner=reserved?pending.Owner:sec.Owner;
                Change(flag,4201+(int)owner+(reserved?10:0),()=>SectorFlag(owner,reserved));
            }
            if(s.Borders) SyncBorders(kind!=BuildingKind.None);
            foreach(var c in s.Civilians)
            {
                int item=-1;
                for(int r=0;r<run.Camp.Stock.Length;r++) if(c.Cargo(r)>0) { item=r; break; }
                float t=(s.Tick%s.Rules.workerStepTicks+fraction)/s.Rules.workerStepTicks;
                if(s.Trails!=null)
                {
                    t=1-(c.TravelLeft-fraction)/ZoneSimulation.TravelTicks(c.From,c.Cell,s.Rules.workerStepTicks);
                    ResidentActor(c,t,fraction,item,worker==c.Id || run.Companion==c.Id);
                    continue;
                }
                Actor(c.Id,c.Owner,c.From,c.Cell,t,0,item,c.Task!=CivilianJob.Exited,worker==c.Id || run.Companion==c.Id);
            }
            foreach(var u in s.Fighters)
            {
                float t=1-(u.MoveTimer-fraction)/ZoneSimulation.TravelTicks(u.From,u.Cell,s.Rules.UnitFor(u.Kind).moveStepTicks);
                Actor(u.Id,u.Owner,u.From,u.Cell,t,1+(int)u.Kind,-1,u.State!=UnitState.Withdrawn,selected.Contains(u.Id));
                if(actors.TryGetValue(u.Id,out var body) && body.main.gameObject.activeSelf)
                {
                    float age=s.Tick+fraction-u.LastAttackTick;
                    float lean=age<4 && !run.Peaceful?Mathf.Sin(age*Mathf.PI/4)*17f:0;
                    body.main.localRotation=Quaternion.Euler(lean,body.main.localEulerAngles.y,0);
                }
            }
            bool preview=kind!=BuildingKind.None && site>=0;
            ghost.gameObject.SetActive(preview);
            if(preview)
            {
                int key=300+(int)kind+(allowed?0:10);
                if(key!=previewKey)
                {
                    Change(ghost,key,()=>Building(kind,allowed?0x50DFAA:0xE96741,true,nile,s.Trails!=null));
                    previewKey=key;
                }
                ghost.position=Point(site);
                ghost.localScale=Vector3.one*.88f;
            }
            bool working=s.Trails!=null && run.GatherItem>=0 && !run.Ended;
            if(!working || preview) HideHarvest();
            int hand=working && run.GatherItem==2?9+(int)run.Zone.FoodAt(run.Gathering):
                working?7+run.GatherItem:run.HelpingSite>0?6:run.Load<0 && !run.Peaceful?3:run.Load;
            held.gameObject.SetActive(!preview && hand>=0);
            if(hand>=0)
            {
                Change(held,hand==2?4900+(int)run.FoodCargo:500+hand,()=>Equipped(hand));
                held.localScale=hand==11?P(-1,1,1):Vector3.one;
                if(working)
                {
                    if(!preview)
                    {
                        if(run.GatherItem==2) GatherFood(fraction);
                        else SwingTool(fraction);
                    }
                    return;
                }
                if(hand==6)
                {
                    float t=(s.Tick+fraction)*s.Rules.TickDuration;
                    float hit=Mathf.Pow(.5f-.5f*Mathf.Cos(3*Mathf.PI*t),2);
                    held.localPosition=P(.31f-.12f*hit,-.33f-.057f*hit,.57f+.14f*hit);
                    held.localRotation=Quaternion.Euler(6+62*hit,-13,-19+10*hit);
                    return;
                }
                float swing=hand==3 && run.Cooldown>0?
                    Mathf.Sin(Mathf.Clamp01((s.Rules.UnitFor(UnitKind.Melee).attackIntervalTicks-run.Cooldown+fraction)/4)*Mathf.PI):0;
                held.localPosition=hand==0?P(.07f,-.25f,.54f):hand==3?
                    P(.4f-.31f*swing,-.41f+.16f*swing,.66f+.31f*swing):P(.31f,-.29f,.56f);
                held.localRotation=hand==0?Quaternion.Euler(0,65,0):hand==3?Quaternion.Euler(21+46*swing,0,-12):Quaternion.identity;
            }
        }

        static Model SectorFlag(FactionId owner,bool reserved)
        {
            var m=new Model();
            int color=owner==FactionId.Player?Teal:owner==FactionId.Enemy?Red:Gold;
            m.Drum(0,0,0,.048f,.047f,1.76f,0x68412C);
            m.Box(.26f,1.53f,0,.5f,.39f,.04f,color);
            if(reserved) m.Box(.26f,1.53f,0,.5f,.11f,.05f,Gold);
            return m;
        }

        public void Dispose()
        {
            if(root!=null) { root.gameObject.SetActive(false); Object.Destroy(root.gameObject); }
            if(gear!=null) { gear.gameObject.SetActive(false); Object.Destroy(gear.gameObject); }
            foreach(var m in owned) Object.Destroy(m);
            if(riverMaterial!=null) Object.Destroy(riverMaterial);
            if(wear!=null) Object.Destroy(wear);
            if(shade!=null) Object.Destroy(shade);
            Object.Destroy(mat);
        }
    }
}
