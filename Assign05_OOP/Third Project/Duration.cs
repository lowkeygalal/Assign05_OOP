using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assign05_OOP.Third_Project
{
    internal class Duration
    {
        private int hours;
        private int minutes;
        private int seconds;
        public int Hours
        {
            get
            {
                return hours;
            }
            set
            {
                hours = value;
            }

        }

        public int Minutes
        {
            get
            {
                return minutes;
            }
            set
            {
                Hours += value / 60;
                minutes = value % 60;
                
               
            }

        }

        public int Seconds
        {
            get
            {
                return seconds;
            }
            set
            {
              Minutes+=value/60;
               seconds= value%60;

            }

        }



        public Duration(int _Hours,int _Minutes,int _Seconds)
        {
            Hours = _Hours;
            Minutes = _Minutes;
            Seconds = _Seconds;
        }
        public Duration(int _Seconds):this(0, 0,_Seconds)
        {
                
        }

        public override bool Equals(object obj)
        {
            return this==(Duration)obj;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Hours,Minutes,Seconds);
        }

        public override string ToString()
        {
            if(hours == 0)
                return $"Minutes: {Minutes}, Seconds: {Seconds}";
            

            else if (Hours == 0 && Minutes == 0)
                return $"Seconds: {Seconds}";
            

            else
                return $"Hours: {Hours}, Minutes: {Minutes}, Seconds: {Seconds}";
        }

        public static Duration operator +(Duration D1, Duration D2)
        {
            int Sec = (D1.Hours * 3600) + (D1.Minutes * 60) + (D1.Seconds) + (D2.Hours * 3600) + (D2.Minutes * 60) + (D2.Seconds);

            return new Duration(Sec);
        }

        public static Duration operator +(Duration D1, int D1Seconds)
        {
            int Sec = (D1.Hours * 3600) + (D1.Minutes * 60) + (D1.Seconds) + D1Seconds;
            return new Duration(Sec);

        }

        public static Duration operator +(int D1Seconds,Duration D1)
        {
            
            return D1+ D1Seconds ;

        }

        public static Duration operator ++(Duration D)
        {
            D.Minutes++;
            return D;

        }

        public static Duration operator --(Duration D)
        {

            if (D.Minutes == 0 && D.Hours>0)
            {
                D.Hours--;
                D.Minutes = 59;
            }
            else if (D.Minutes > 0)
            {
                D.Minutes--;
            }

            else if(D.Hours==0&&D.Minutes==0)
            {
                D.Seconds = 0;
            }
            return D;

        }

        public static Duration operator - (Duration D1,Duration D2)
        {
            int DU1 = (D1.Hours * 3600) + (D1.Minutes * 60)+(D1.Seconds);
            int DU2 = (D2.Hours * 3600) + (D2.Minutes * 60)+(D2.Seconds);
            int Diff=DU1 - DU2;
            if (Diff>0)
            { 
                return new Duration(Diff);
            }
            else
            {
                return new Duration(0);
                
            }

        }


        public static bool operator == (Duration D1,Duration D2)
        {
            int Sec1 = (D1.Hours * 3600) + (D1.Minutes * 60) + (D1.Seconds);
            int Sec2 = (D2.Hours * 3600) + (D2.Minutes * 60) + (D2.Seconds);
            if(Sec1==Sec2)
            {
                return true;
            }
            return false;


        }

        public static bool operator !=(Duration D1, Duration D2)
        {
            
            return !(D1==D2);


        }

        public static bool operator > (Duration D1,Duration D2)
        {
            int Sec1 = (D1.Hours * 3600) + (D1.Minutes * 60) + (D1.Seconds);
            int Sec2 = (D2.Hours * 3600) + (D2.Minutes * 60) + (D2.Seconds);
            if(Sec1>Sec2)
            {
                return true;
            }
            return false;

        }

        public static bool operator <(Duration D1, Duration D2)
        {
            int Sec1 = (D1.Hours * 3600) + (D1.Minutes * 60) + (D1.Seconds);
            int Sec2 = (D2.Hours * 3600) + (D2.Minutes * 60) + (D2.Seconds);
            if (Sec1 < Sec2)
            {
                return true;
            }
            return false;

        }

        public static bool operator >=(Duration D1, Duration D2)
        {
            int Sec1 = (D1.Hours * 3600) + (D1.Minutes * 60) + (D1.Seconds);
            int Sec2 = (D2.Hours * 3600) + (D2.Minutes * 60) + (D2.Seconds);
            if (Sec1 >= Sec2)
            {
                return true;
            }
            return false;

        }

        public static bool operator <=(Duration D1, Duration D2)
        {
            int Sec1 = (D1.Hours * 3600) + (D1.Minutes * 60) + (D1.Seconds);
            int Sec2 = (D2.Hours * 3600) + (D2.Minutes * 60) + (D2.Seconds);
            if (Sec1 <= Sec2)
            {
                return true;
            }
            return false;

        }

        public static bool operator true (Duration D)
        {
            int Sec= (D.Hours * 3600) + (D.Minutes * 60) + (D.Seconds);
            return Sec > 0;

        }

        public static bool operator false(Duration D)
        {
            int Sec = (D.Hours * 3600) + (D.Minutes * 60) + (D.Seconds);
            return Sec <= 0;

        }

        public static explicit operator DateTime (Duration D)
        {
            DateTime now = DateTime.Now;
            int Sec = (D.Hours*3600) + (D.Minutes*60) + (D.Seconds);
            return now.AddSeconds(Sec);


        }




    }
}
