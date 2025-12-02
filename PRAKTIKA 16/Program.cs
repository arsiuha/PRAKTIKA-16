using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRAKTIKA_16
{
    //задание 1
    class Point
    {
        public int X { get; set; }
        public int Y { get; set; }
        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }
        public static Point operator +(Point a, Point b)
        {
            int totalX = a.X + b.X;
            int totalY = a.Y + b.Y;
            return new Point(totalX, totalY);
        }
        public static Point operator -(Point a, Point b)
        {
            int totalX = a.X - b.X;
            int totalY = a.Y - b.Y;
            return new Point(totalX, totalY);
        }
        public override string ToString()
        {
            return $"({X}, {Y})";
        }

    }

    //задание 2
    class Score
    {
        private int[] scores = new int[3];
        private string[] subjects = { "Математика", "Русский", "Физика" };
        public int this[string subject]
        {
            get
            {
                if (subjects.Contains(subject))
                {
                    int index = 0;
                    foreach (string s in subjects)
                    {
                        if (s.Equals(subject)) break;
                        index++;
                    }
                    return scores[index];
                }
                return 0;
            }
            set
            {
                if (subjects.Contains(subject))
                {
                    int index = 0;
                    foreach (string s in subjects)
                    {
                        if (s.Equals(subject)) break;
                        index++;
                    }
                    scores[index] = value;
                }
            }
        }
        public string GetSubject(int index)
        {
            if (index < scores.Length && index >= 0)
                return subjects[index];
            return null;
        }
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < scores.Length; i++)
            {
                sb.Append($"{subjects[i]}: {scores[i]}\n");
            }
            return sb.ToString();
        }
    }

    //задание 3
    class Money
    {
        public int Rubles { get; set; }
        public int Kopecks { get; set; }
        public Money(int rubles, int kopecks)
        {
            Rubles = rubles;
            Kopecks = kopecks;
        }
        public static Money operator +(Money a, Money b)
        {
            int totalRubles = a.Rubles + b.Rubles;
            int totalKopecks = a.Kopecks + b.Kopecks;
            totalRubles += totalKopecks / 100;
            totalKopecks = totalKopecks % 100;
            return new Money(totalRubles, totalKopecks);
        }
        public static bool operator ==(Money a, Money b)
        {
            if (a.Rubles == b.Rubles && a.Kopecks == b.Kopecks) return true;
            else return false;
        }
        public static bool operator !=(Money a, Money b)
        {
            if (a.Rubles == b.Rubles && a.Kopecks == b.Kopecks) return false;
            else return true;
        }
        public override string ToString()
        {
            return $"Рубли: {Rubles}, Копейки: {Kopecks}";
        }
    }

    //задание 4
    class Vector
    {
        private double[] mass = new double[3];
        public Vector(double a, double b, double c)
        {
            mass[0] = a;
            mass[1] = b;
            mass[2] = c;
        }
        public double this[int index]
        {
            get
            {
                if (index < 0 || index >= mass.Length) return 0;
                else return mass[index];
            }
            set
            {
                if (index < 0 || index >= mass.Length) Console.WriteLine("Неверный индекс");
                else mass[index] = value;
            }
        }
        public static double operator *(Vector a, Vector b)
        {
            double res = 0;
            for (int i = 0; i < a.mass.Length; i++)
            {
                res = a.mass[i] * b.mass[i];
            }
            return res;
        }
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("[ ");
            foreach (double m in mass)
            {
                sb.Append(m.ToString() + ", ");
            }
            sb.Append(" ]");
            return sb.ToString();
        }
    }

    //задание 5
    class Time
    {
        private int[] time = new int[3];
        public int this[int index]
        {
            get
            {
                if (index < 0 || index > time.Length) return 0;
                else return time[index];
            }
            set
            {
                if (index < 0 || index > time.Length) Console.WriteLine("Неверный индекс");
                else
                {
                    if (index == 0)
                        time[index] = value > 0 && value <= 24 ? value : 0;
                    else
                        time[index] = value > 0 && value <= 60 ? value : 0;
                }
            }
        }
        public Time(int a, int b, int c)
        {
            time[0] = a; time[1] = b; time[2] = c;
        }

        public static bool operator >(Time a, Time b)
        {
            if (a.time[0] > b.time[0]) return true;
            else if (a.time[0] < b.time[0]) return false;
            else
            {
                if (a.time[1] > b.time[1]) return true;
                else if (a.time[0] < b.time[0]) return false;
                else
                {
                    if (a.time[2] > b.time[2]) return true;
                    else if (a.time[2] == b.time[2]) return false;
                    else return false;
                }
            }
        }
        public static bool operator <(Time a, Time b)
        {
            if (a.time[0] > b.time[0]) return false;
            else if (a.time[0] < b.time[0]) return true;
            else
            {
                if (a.time[1] > b.time[1]) return false;
                else if (a.time[0] < b.time[0]) return true;
                else
                {
                    if (a.time[2] > b.time[2]) return false;
                    else if (a.time[2] == b.time[2]) return false;
                    else return true;
                }
            }
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < time.Length; i++)
            {
                if (i == time.Length - 1) sb.Append(time[i]);
                else sb.Append(time[i].ToString() + ':');
            }
            return sb.ToString();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //задание 1
            Point p1 = new Point(1, 2);
            Point p2 = new Point(3, 4);
            Console.WriteLine(p1 + p2);
            Console.WriteLine(p2 - p1);
            Console.WriteLine();

            //задание 2
            var s = new Score();
            s["Математика"] = 5;
            s["Русский"] = 4;
            Console.WriteLine(s);
            Console.WriteLine();

            //задание 3
            var m1 = new Money(10, 50);
            var m2 = new Money(5, 75);
            Console.WriteLine(m1 + m2);
            Console.WriteLine(m1 == new Money(10, 50));
            Console.WriteLine();

            //задание 4
            Vector v1 = new Vector(1, 2, 3);
            Vector v2 = new Vector(4, 5, 6);
            Console.WriteLine(v1 * v2);
            v1[1] = 10;
            Console.WriteLine(v1);
            Console.WriteLine();

            //задание 5
            var t1 = new Time(14, 35, 9);
            var t2 = new Time(9, 10, 5);
            Console.WriteLine(t1 > t2);
            Console.WriteLine(t1[1]);
            t2[2] = 59;
            Console.WriteLine(t2);
        }

    }

}
