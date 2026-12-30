using System;
using System.IO;
using Lumen.Simulation;
using Lumen.Progression;

namespace Lumen.Persistence
{
    [Serializable]
    public sealed class ValleyRecord
    {
        public int schema,generation;
        public string version,payload,checksum;
    }

    [Serializable]
    public sealed class ValleyRun
    {
        public ValleyState state;
        public float heading,pitch;
        public bool english;
    }

    public sealed class ValleySave
    {
        readonly string file;
        readonly ISaveSerializer json;
        readonly ISaveStorage disk;
        readonly ValleyRules rules;
        readonly ResearchGraph graph;
        int generation;

        public ValleySave(string directory,ISaveStorage disk,ISaveSerializer json,ValleyRules rules,ResearchGraph graph)
        {
            file=Path.Combine(directory,"lumen_pc1");
            this.disk=disk;
            this.json=json;
            this.rules=rules;
            this.graph=graph;
        }

        static string Hash(ValleyRecord r) =>
            SaveManager.ComputeFnv1a64Hex(r.schema+"|"+r.generation+"|"+r.version+"|"+r.payload);

        ValleyRecord Read(string path)
        {
            var r=json.FromJson<ValleyRecord>(disk.ReadAllText(path));
            if(r==null || r.generation<1 || string.IsNullOrEmpty(r.payload) || r.checksum!=Hash(r))
                throw new InvalidDataException("Invalid valley record");
            if(r.schema!=1 || r.version!=rules.version) throw new NotSupportedException("Unsupported valley version");
            return r;
        }

        public ValleyDelivery Load(out ValleyRun run)
        {
            ValleyDelivery best=null;
            run=null;
            generation=0;
            bool exists=false;
            for(int i=0;i<2;i++)
            {
                string path=file+"."+i;
                if(!disk.Exists(path)) continue;
                exists=true;
                try
                {
                    var r=Read(path);
                    if(r.generation<=generation) continue;
                    var candidate=json.FromJson<ValleyRun>(r.payload);
                    if(candidate?.state==null || !(Math.Abs(candidate.heading)<=360) ||
                       !(Math.Abs(candidate.pitch)<=80)) continue;
                    best=new ValleyDelivery(rules,graph,candidate.state);
                    run=candidate;
                    generation=r.generation;
                }
                catch(Exception e) when(e is ArgumentException || e is InvalidDataException) { }
            }
            if(best==null && exists) throw new InvalidDataException("No valid PC-1 save");
            return best ?? new ValleyDelivery(rules,graph);
        }

        public void Write(ValleyDelivery world,float heading,float pitch,bool english)
        {
            var run=new ValleyRun{state=world.Snapshot(),heading=heading,pitch=pitch,english=english};
            var r=new ValleyRecord{schema=1,version=rules.version,generation=checked(generation+1),payload=json.ToJson(run)};
            r.checksum=Hash(r);
            string path=file+"."+(r.generation%2);
            disk.WriteTemp(path+".tmp",json.ToJson(r));
            if(Read(path+".tmp").checksum!=r.checksum) throw new InvalidDataException("PC-1 write verification");
            disk.ReplaceAtomic(path+".tmp",path);
            generation=r.generation;
        }
    }
}
