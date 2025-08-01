using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assign05_OOP
{
    internal class Point3D:ICloneable,IComparable<Point3D>
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }

        public Point3D(int _X,int _Y,int _Z) 
        {
            X = _X;
            Y = _Y;
            Z = _Z;

        }
        public Point3D(int _X,int _Y):this(_X,_Y,0)
        {
                
        }

        public Point3D(int _X) : this(_X, 0, 0)
        {

        }
        public Point3D() : this(0, 0, 0)
        {

        }


        public override string ToString()
        {
            return $"Point Coordinates: ({X}, {Y}, {Z})";
        }

       public static bool operator ==(Point3D A , Point3D B)
        {
            if(A.X==B.X && A.Y==B.Y && A.Z==B.Z)
            {
                return true ;
            }
            else
            {
                return false ;
            }
            
        }
        public static bool operator != (Point3D A, Point3D B)
        {
                return !(A==B);
        }

        //This part is from ChatGPT it told me that when i overload ==
        //Then i have to override Equals() and GetHashCode too

        public override bool Equals(object? obj)
        {
            if (obj == null)
                return false ;

            return this==(Point3D) obj;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X,Y,Z);
        }

        public object Clone()
        {
            return new Point3D(this.X,this.Y,this.Z);
        }

        public int CompareTo(Point3D? other)
        {
            if (this is null)
                return -1;

            else if (other is null)
                return 1;

            else if (this.X > other.X)
                return 1;

            else if (this.X < other.X)
                return -1;

            else
            {
                if (this.Y > other.Y)
                    return 1;

                else if (this.Y < other.Y)
                    return -1;

                else
                    return 0;

            }

        }

        





    }
}
