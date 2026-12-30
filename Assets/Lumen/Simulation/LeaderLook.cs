using System;

namespace Lumen.Simulation
{
    [Serializable]
    public sealed class LeaderLook
    {
        public int version=1;
        public bool female;
        public int skin=3,hair=0,style=1,iris=1,cloth=0;
        public int height=5,shoulders=5,build=5,jaw=5,cheeks=5,eyes=5,brows=5,nose=5,lips=5;
        public bool beard;
        public LeaderLook Copy() => (LeaderLook)MemberwiseClone();
        public void Validate()
        {
            if(version!=1 || (uint)skin>=7 || (uint)hair>=5 || (uint)style>=5 || (uint)iris>=5 || (uint)cloth>=5)
                throw new ArgumentException("Unknown appearance");
            foreach(int n in new[]{height,shoulders,build,jaw,cheeks,eyes,brows,nose,lips})
                if((uint)n>10) throw new ArgumentException("Invalid body parameter");
        }
    }
}
