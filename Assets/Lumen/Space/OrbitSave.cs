using System;
using System.IO;
using Lumen.Persistence;

namespace Lumen.Space
{
    [Serializable]
    public sealed class OrbitRecord
    {
        public int schema, generation;
        public string content, payload, checksum;
    }

    // One world per profile, two alternating generations. The latest good file is never the write target.
    public sealed class OrbitSave
    {
        readonly ISaveSerializer json;
        readonly ISaveStorage disk;
        readonly string file;
        readonly OrbitRules rules;
        int generation;

        public OrbitSave(OrbitRules rules, ISaveSerializer json, ISaveStorage disk, string file)
        {
            this.rules=rules;
            this.json=json;
            this.disk=disk;
            this.file=file;
        }

        static string Checksum(OrbitRecord r) =>
            SaveManager.ComputeFnv1a64Hex(r.schema+"|"+r.generation+"|"+r.content+"|"+r.payload);

        OrbitRecord Read(string path)
        {
            var data=json.FromJson<OrbitRecord>(disk.ReadAllText(path));
            if(data==null || data.generation<=0 || string.IsNullOrEmpty(data.payload) || data.checksum!=Checksum(data))
                throw new InvalidDataException("Invalid orbital record.");
            return data;
        }

        public OrbitSimulation Load()
        {
            OrbitSimulation best=null;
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
                    if(r.schema!=1 || r.content!=rules.version) throw new NotSupportedException("Incompatible orbit version.");
                    var state=json.FromJson<OrbitState>(r.payload);
                    if(state==null) throw new InvalidDataException("Empty orbit.");
                    best=new OrbitSimulation(rules,state);
                    generation=r.generation;
                }
                catch(Exception e) when(e is ArgumentException || e is InvalidDataException) { }
            }
            if(best==null && exists) throw new InvalidDataException("No valid orbital save.");
            return best ?? new OrbitSimulation(rules);
        }

        public void Save(OrbitSimulation sim)
        {
            var s=sim.Snapshot();
            sim.ValidateState(s);
            var record=new OrbitRecord {schema=1,generation=generation+1,content=rules.version,payload=json.ToJson(s)};
            record.checksum=Checksum(record);
            string path=file+"."+(record.generation%2);
            disk.WriteTemp(path+".tmp",json.ToJson(record));
            if(Read(path+".tmp").checksum!=record.checksum) throw new InvalidDataException("Orbit write verification failed.");
            disk.ReplaceAtomic(path+".tmp",path);
            generation=record.generation;
        }
    }
}
