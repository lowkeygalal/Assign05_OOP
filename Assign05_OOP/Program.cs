using Assign05_OOP.Second_Project;
using Assign05_OOP.Third_Project;

namespace Assign05_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //It took me lotta time so plz check it Eng Mira plz plz plz (:

            #region First Project

            #region Input the Points by using(TryParse-Parse-Convert)
            //int X = 0, Y = 0, Z = 0;
            //bool IsParsed;
            //do
            //{
            //    Console.WriteLine("Enter first point X");
            //    IsParsed = int.TryParse(Console.ReadLine(), out X);

            //} while (!IsParsed);

            //do
            //{
            //    try
            //    {

            //        Console.WriteLine("Enter first point Y");
            //        Y = int.Parse(Console.ReadLine());
            //        IsParsed = true;

            //    }

            //    catch
            //    {
            //        IsParsed = false;
            //    }

            //} while (!IsParsed);

            //do
            //{
            //    try
            //    {
            //        Console.WriteLine("Enter first point Z");
            //        Z = Convert.ToInt32(Console.ReadLine());
            //        IsParsed = true;
            //    }

            //    catch
            //    {
            //        IsParsed = false;
            //    }



            //} while (!IsParsed);

            //Point3D P1 = new Point3D(X, Y, Z);

            //do
            //{
            //    Console.WriteLine("Enter Second point X");
            //    IsParsed = int.TryParse(Console.ReadLine(), out X);
            //    IsParsed = true;

            //} while (!IsParsed);

            //do
            //{
            //    try
            //    {

            //        Console.WriteLine("Enter Second point Y");
            //        Y = int.Parse(Console.ReadLine());
            //        IsParsed = true;

            //    }

            //    catch
            //    {
            //        IsParsed = false;
            //    }

            //} while (!IsParsed);

            //do
            //{
            //    try
            //    {
            //        Console.WriteLine("Enter Second point Z");
            //        Z = Convert.ToInt32(Console.ReadLine());
            //        IsParsed = true;
            //    }

            //    catch
            //    {
            //        IsParsed = false;
            //    }



            //} while (!IsParsed);

            //Point3D P2 = new Point3D(X, Y, Z);
            //Console.Clear();
            //Console.WriteLine($"P1: {P1}\nP2: {P2}");

            //string? S;
            //do
            //{
            //    Console.WriteLine("Enter ok if you want to Continue");
            //    S = Console.ReadLine();
            //} while (S != "ok" && S != "Ok" && S != "OK" && S != "oK");

            //Console.Clear();

            #endregion

            #region Check for == without overloading
            //if (P1 == P2)
            //{
            //    Console.WriteLine("equal");
            //}
            //else
            //{
            //    Console.WriteLine("not equal");
            //}
            ////It will print not equal even if we entered the same point in P1 & P2
            #endregion

            #region Array of Points
            //Point3D[] PointsArray =
            //{
            //    new Point3D(),
            //    new Point3D()
            //};
            //int HelpPointsArray;
            //Console.WriteLine("Enter the first point X of the array");
            //int.TryParse(Console.ReadLine(), out HelpPointsArray);
            //PointsArray[0].X = HelpPointsArray;

            //Console.WriteLine("Enter the first point Y of the array");
            //int.TryParse(Console.ReadLine(), out HelpPointsArray);
            //PointsArray[0].Y = HelpPointsArray;

            //Console.WriteLine("Enter the first point Z of the array");
            //int.TryParse(Console.ReadLine(), out HelpPointsArray);
            //PointsArray[0].Z = HelpPointsArray;

            //Console.WriteLine("Enter the Second point X of the array");
            //int.TryParse(Console.ReadLine(), out HelpPointsArray);
            //PointsArray[1].X = HelpPointsArray;

            //Console.WriteLine("Enter the Second point Y of the array");
            //int.TryParse(Console.ReadLine(), out HelpPointsArray);
            //PointsArray[1].Y = HelpPointsArray;

            //Console.WriteLine("Enter the Second point Z of the array");
            //int.TryParse(Console.ReadLine(), out HelpPointsArray);
            //PointsArray[1].Z = HelpPointsArray;

            //if (PointsArray[0].CompareTo(PointsArray[1]) == 1)
            //    Console.WriteLine("P1 > P2");

            //else if (PointsArray[0].CompareTo(PointsArray[1]) == -1)
            //    Console.WriteLine("P2 > P1");

            //else
            //    Console.WriteLine("Equals");

            //Console.WriteLine("Enter ok if you want to see the points after cloning");
            //string? C;
            //do
            //{
            //    C = Console.ReadLine();
            //} while (C != "ok" && C != "Ok" && C != "OK" && C != "oK");

            //PointsArray[1] = (Point3D)PointsArray[0].Clone();

            //Console.Clear();

            //Console.WriteLine("After Cloning");
            //Console.WriteLine($"P1: {PointsArray[0]}\nP2: {PointsArray[1]}");


            #endregion


            #endregion

            #region Second Project
            //int X, Y;
            //bool IsParsed;
            //do
            //{
            //    Console.WriteLine("Enter the first number");
            //    IsParsed =int.TryParse(Console.ReadLine(), out X);

            //} while (!IsParsed);

            //do
            //{
            //    Console.WriteLine("Enter the Second number");
            //    IsParsed = int.TryParse(Console.ReadLine(), out Y);

            //} while (!IsParsed);

            //char OP;

            //do
            //{
            //    Console.WriteLine("Enter the operation you want to do (+,-,*,/)");
            //    char.TryParse(Console.ReadLine(), out OP);

            //} while (OP !='+' && OP != '-' && OP != '*' && OP != '/');

            //switch (OP)
            //{
            //    case '+':
            //        Console.WriteLine($"The Sum = {Maths.Add(X,Y)}");
            //        break;

            //    case '-':
            //        Console.WriteLine($"The Substract = {Maths.Subtract(X, Y)}");
            //        break;

            //    case '*':
            //        Console.WriteLine($"The Multiply = {Maths.Multiply(X, Y)}");
            //        break;

            //    case '/':
            //        Console.WriteLine($"The Divide = {Maths.Divide(X, Y)}");
            //        break;

            //    default:
            //        Console.WriteLine("Unsupported Operation");
            //        break;
            //}

            #endregion

            #region Third Project
            Duration D1 = new Duration(1,15,10);
            Duration D2 = new Duration(2, 30, 19);
            Duration D3 = new Duration(0,0,0);
            ////you can check any of this overloads as you like
            ////●	D3=D1+D2
            //D3 = D1 + D2;
            //Console.WriteLine(D3);
            //●	D3=D1 + 7800
            //D3 = D1 + 7800;
            //Console.WriteLine(D3);
            //●	D3=666+D3
            //D3 = 666 + D3;
            //Console.WriteLine(D3);
            //●	D3= ++D1 (Increase One Minute)
            //D3 = ++D1;
            //Console.WriteLine(D3);
            //●	D3 = --D2 (Decrease One Minute)
            //D3 = --D2;
            //Console.WriteLine(D3);
            //●	D1= D1 -D2
            //D2 = D2 - D1;
            //Console.WriteLine(D2);
            //●	If (D1>D2)
            //if(D2>D1)
            //{
            //    Console.WriteLine("D2>D1");
            //}
            //●	If (D1<=D2)
            //if(D1<=D2)
            //{
            //    Console.WriteLine("D1<=D2");
            //}
            //●	If (D1)
            //if(D1)
            //{
            //    Console.WriteLine("D1 is here");
            //}
            //●	DateTime Obj = (DateTime) D1
            //DateTime now = DateTime.Now;
            //Console.WriteLine(now.AddHours(D1.Hours));

            #endregion




        }
    }
}
