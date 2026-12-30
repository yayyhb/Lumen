using System.Collections.Generic;
using UnityEngine;

namespace Lumen.Space
{
    // One vertex-coloured mesh per moving assembly or static landscape.
    internal sealed class OrbitMesh
    {
        readonly List<Vector3> vertices=new List<Vector3>();
        readonly List<Color32> colors=new List<Color32>();
        readonly List<int> indices=new List<int>();

        internal void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int rgb)
        {
            int k=vertices.Count;
            var col=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,(byte)(rgb>>24));
            vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
            for(int i=0;i<4;i++) colors.Add(col);
            indices.Add(k); indices.Add(k+1); indices.Add(k+2);
            indices.Add(k+2); indices.Add(k+3); indices.Add(k);
        }

        public void Box(float x,float y,float z,float w,float h,float depth,int color,float yaw=0,float roll=0)
        {
            var p=new Vector3(x,y,z);
            var q=Quaternion.Euler(0,yaw,roll);
            var a=q*Vector3.right*(w*.5f);
            var b=q*Vector3.up*(h*.5f);
            var c=q*Vector3.forward*(depth*.5f);
            void Side(Vector3 center,Vector3 u,Vector3 v) =>
                Face(center-u-v,center+u-v,center+u+v,center-u+v,color);
            Side(p+a,b,c); Side(p-a,c,b);
            Side(p+b,c,a); Side(p-b,a,c);
            Side(p+c,a,b); Side(p-c,b,a);
        }

        static Vector3 Radial(float a) => new Vector3(Mathf.Sin(a),0,Mathf.Cos(a));

        public void Drum(float x,float y,float z,float bottom,float top,float h,int color,int sides=12)
        {
            var low=new Vector3(x,y,z);
            var high=low+Vector3.up*h;
            var a=Radial(0);
            for(int i=1;i<=sides;i++)
            {
                var b=Radial(2*Mathf.PI*i/sides);
                Face(low+a*bottom,low+b*bottom,high+b*top,high+a*top,color);
                if(top>0) Face(high,high+a*top,high+b*top,high,color);
                if(bottom>0) Face(low,low+b*bottom,low+a*bottom,low,color);
                a=b;
            }
        }

        public void Ring(float x,float y,float z,float radius,float width,int color,int sides=48)
        {
            var p=new Vector3(x,y,z);
            var a=Radial(0);
            for(int i=1;i<=sides;i++)
            {
                var b=Radial(2*Mathf.PI*i/sides);
                Face(p+a*(radius-width),p+a*radius,p+b*radius,p+b*(radius-width),color);
                a=b;
            }
        }

        public void Globe(float x,float y,float z,float r,int[] bands,int sides=16)
        {
            var p=new Vector3(x,y,z);
            Vector3 Point(float a,float b) => p+r*(Mathf.Cos(b)*Radial(a)+Mathf.Sin(b)*Vector3.up);
            for(int j=0;j<bands.Length;j++)
            {
                float b=Mathf.PI*(j/(float)bands.Length-.5f),step=Mathf.PI/bands.Length;
                for(int i=0;i<sides;i++)
                {
                    float a=2*Mathf.PI*i/sides,d=2*Mathf.PI/sides;
                    Face(Point(a,b),Point(a+d,b),Point(a+d,b+step),Point(a,b+step),bands[j]);
                }
            }
        }

        public void Star(Vector3 position,float size,int color)
        {
            var u=Vector3.Cross(position.normalized,Vector3.up).normalized*size;
            var v=Vector3.Cross(u,position.normalized);
            Face(position-u,position+v,position+u,position-v,color);
        }

        public Mesh Finish(string name)
        {
            var m=new Mesh {name=name};
            if(vertices.Count>65535) m.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            m.SetVertices(vertices);
            m.SetColors(colors);
            m.SetTriangles(indices,0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            m.UploadMeshData(true);
            return m;
        }
    }
}
