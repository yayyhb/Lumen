using System;
using System.IO;
using Lumen.Simulation;
using Lumen.Campaign;
using Lumen.Networking;

namespace Lumen.Persistence
{
    public sealed class AllianceSave
    {
        readonly string file;
        readonly CampaignCatalog catalog;
        readonly ZoneRules rules;
        readonly ISaveStorage disk;
        readonly ISaveSerializer json;
        int generation;
        public string Version {get;}
        public bool Exists=>disk.Exists(file+".0") || disk.Exists(file+".1");

        public AllianceSave(string folder,ISaveStorage storage,ISaveSerializer serializer,CampaignCatalog data,ZoneRules stone)
        {
            file=Path.Combine(folder,"lumen_pc5");
            catalog=data; rules=stone; disk=storage; json=serializer;
            Version="pc5-1/"+data.Data.contentVersion+"/"+stone.ComputeContentHash();
        }

        static string Hash(FrontRecord r)=>SaveManager.ComputeFnv1a64Hex(
            r.schema+"|"+r.generation+"|"+r.content+"|"+r.payload);

        Alliance Decode(string path,out int rev)
        {
            var r=json.FromJson<FrontRecord>(disk.ReadAllText(path));
            if(r==null || r.generation<1 || r.checksum!=Hash(r)) throw new InvalidDataException("Damage");
            if((r.schema!=1 && r.schema!=2) || r.content!=Version) throw new NotSupportedException("Version");
            rev=r.generation;
            return Alliance.Restore(catalog,rules,json.FromJson<AllianceState>(r.payload));
        }

        public Alliance Load()
        {
            Alliance result=null;
            generation=0;
            for(int i=0;i<2;i++)
            {
                string path=file+"."+i;
                if(!disk.Exists(path)) continue;
                try
                {
                    var game=Decode(path,out int rev);
                    if(rev%2!=i || rev<=generation) continue;
                    generation=rev;
                    result=game;
                }
                catch(Exception e) when(e is InvalidDataException || e is ArgumentException ||
                    e is InvalidOperationException || e is NullReferenceException || e is IndexOutOfRangeException ||
                    e is FormatException || e is System.Collections.Generic.KeyNotFoundException) { }
            }
            if(result==null && Exists) throw new InvalidDataException("No valid PC-5 save");
            return result;
        }

        public void Write(Alliance group)
        {
            if(generation==0 && Exists) Load();
            var r=new FrontRecord{schema=2,content=Version,generation=checked(generation+1),payload=json.ToJson(group.Export())};
            r.checksum=Hash(r);
            var path=file+"."+(r.generation%2);
            disk.WriteTemp(path+".tmp",json.ToJson(r));
            Decode(path+".tmp",out int read);
            if(read!=r.generation) throw new InvalidDataException("Failed to verify PC-5");
            disk.ReplaceAtomic(path+".tmp",path);
            generation=r.generation;
            group.Saved();
        }
    }
}
