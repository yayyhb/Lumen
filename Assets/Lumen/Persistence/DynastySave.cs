using System;
using System.IO;
using Lumen.Simulation;
using Lumen.Campaign;

namespace Lumen.Persistence
{
    [Serializable]
    public sealed class DynastySnapshot
    {
        public DynastyState campaign;
        public float heading,pitch;
        public bool english;
    }

    // One envelope holds the active zone, entry checkpoint, ancestry, legacy and all pending loads.
    public sealed class DynastySave
    {
        readonly string file,version;
        readonly ISaveStorage disk;
        readonly ISaveSerializer json;
        readonly CampaignCatalog catalog;
        readonly ZoneRules stone;
        int generation;

        public DynastySave(string directory,ISaveStorage disk,ISaveSerializer json,CampaignCatalog catalog,ZoneRules stone)
        {
            file=Path.Combine(directory,stone.RiverCrossing?"lumen_pc6":"lumen_pc4");
            this.disk=disk;
            this.json=json;
            this.catalog=catalog;
            this.stone=stone;
            version="pc4-1/"+catalog.Data.contentVersion+"/"+stone.contentVersion;
        }

        static string Hash(FrontRecord r)=>SaveManager.ComputeFnv1a64Hex(
            r.schema+"|"+r.generation+"|"+r.content+"|"+r.payload);

        Dynasty Decode(string path,out int rev,out DynastySnapshot snapshot)
        {
            var r=json.FromJson<FrontRecord>(disk.ReadAllText(path));
            if(r==null || r.generation<1 || string.IsNullOrEmpty(r.payload) || r.checksum!=Hash(r))
                throw new InvalidDataException("Invalid PC-4 record");
            if(r.schema<1 || r.schema>3 || r.content!=version) throw new NotSupportedException("Unsupported PC-4 save");
            snapshot=json.FromJson<DynastySnapshot>(r.payload);
            if(snapshot?.campaign==null || !(Math.Abs(snapshot.heading)<=360) || !(Math.Abs(snapshot.pitch)<=80))
                throw new InvalidDataException("Invalid PC-4 pose");
            if(r.schema==1)
            {
                var s=snapshot.campaign;
                s.family.UpgradeSingleChild(s.active.people);
                s.entryFamily.UpgradeSingleChild(s.entry.people);
            }
            rev=r.generation;
            return new Dynasty(catalog,stone,snapshot.campaign);
        }

        public Dynasty Load(out DynastySnapshot snapshot)
        {
            Dynasty best=null;
            snapshot=null;
            generation=0;
            bool exists=false;
            for(int i=0;i<2;i++)
            {
                string path=file+"."+i;
                if(!disk.Exists(path)) continue;
                exists=true;
                try
                {
                    var game=Decode(path,out var rev,out var state);
                    if(rev<=generation) continue;
                    generation=rev;
                    snapshot=state;
                    best=game;
                }
                catch(Exception e) when(e is ArgumentException || e is InvalidDataException ||
                    e is NullReferenceException || e is IndexOutOfRangeException || e is FormatException ||
                    e is InvalidOperationException || e is System.Collections.Generic.KeyNotFoundException) { }
            }
            if(best==null && exists) throw new InvalidDataException("No valid PC-4 generation");
            return best;
        }

        public void Write(Dynasty game,float heading,float pitch,bool english)
        {
            var state=new DynastySnapshot{campaign=game.Export(),heading=heading,pitch=pitch,english=english};
            var r=new FrontRecord{schema=3,content=version,generation=checked(generation+1),payload=json.ToJson(state)};
            r.checksum=Hash(r);
            string path=file+"."+(r.generation%2);
            disk.WriteTemp(path+".tmp",json.ToJson(r));
            Decode(path+".tmp",out int rev,out _);
            if(rev!=r.generation) throw new InvalidDataException("PC-4 generation mismatch");
            disk.ReplaceAtomic(path+".tmp",path);
            generation=r.generation;
        }
    }
}
