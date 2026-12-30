using System;
using System.IO;
using Lumen.Simulation;

namespace Lumen.Persistence
{
    [Serializable]
    public sealed class FrontRecord
    {
        public int schema,generation;
        public string content,payload,checksum;
    }

    [Serializable]
    public sealed class FrontSnapshot
    {
        public FrontState state;
        public float heading,pitch;
        public bool english;
    }

    public sealed class FrontSave
    {
        readonly string file;
        readonly ISaveSerializer json;
        readonly ISaveStorage disk;
        readonly ZoneRules rules;
        int generation;

        readonly bool characterMode;
        public FrontSave(string directory,ISaveStorage disk,ISaveSerializer json,ZoneRules rules,bool characterMode=false)
        {
            this.characterMode=characterMode;
            file=Path.Combine(directory,characterMode?"lumen_pc3":"lumen_pc2");
            this.disk=disk;
            this.json=json;
            this.rules=rules;
        }

        static string Hash(FrontRecord r) =>
            SaveManager.ComputeFnv1a64Hex(r.schema+"|"+r.generation+"|"+r.content+"|"+r.payload);

        FrontRecord Read(string path)
        {
            var r=json.FromJson<FrontRecord>(disk.ReadAllText(path));
            if(r==null || r.generation<1 || string.IsNullOrEmpty(r.payload) || r.checksum!=Hash(r))
                throw new InvalidDataException("Invalid valley snapshot");
            if(r.schema!=(characterMode?2:1) || r.content!=rules.contentVersion) throw new NotSupportedException("Unsupported valley version");
            return r;
        }

        public FrontRun Load(out FrontSnapshot snapshot)
        {
            FrontRun best=null;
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
                    var r=Read(path);
                    if(r.generation<=generation) continue;
                    var candidate=json.FromJson<FrontSnapshot>(r.payload);
                    if(candidate?.state==null || !(Math.Abs(candidate.heading)<=360) ||
                       !(Math.Abs(candidate.pitch)<=80)) continue;
                    if(!characterMode) candidate.state.people=null;
                    var run=new FrontRun(rules,candidate.state);
                    if(run.HasPeople!=characterMode) continue;
                    best=run;
                    snapshot=candidate;
                    generation=r.generation;
                }
                catch(Exception e) when(e is ArgumentException || e is InvalidDataException ||
                    e is NullReferenceException || e is IndexOutOfRangeException || e is FormatException) { }
            }
            if(best==null && exists) throw new InvalidDataException("No valid valley save");
            return best;
        }

        public void Write(FrontRun run,float heading,float pitch,bool english)
        {
            if(run.HasPeople!=characterMode) throw new ArgumentException("Wrong save slot");
            var state=new FrontSnapshot{state=run.Snapshot(),heading=heading,pitch=pitch,english=english};
            var r=new FrontRecord{schema=characterMode?2:1,content=rules.contentVersion,generation=checked(generation+1),payload=json.ToJson(state)};
            r.checksum=Hash(r);
            string path=file+"."+(r.generation%2);
            disk.WriteTemp(path+".tmp",json.ToJson(r));
            if(Read(path+".tmp").checksum!=r.checksum) throw new InvalidDataException("Valley write verification failed");
            disk.ReplaceAtomic(path+".tmp",path);
            generation=r.generation;
        }
    }
}
