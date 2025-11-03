using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        class Triangle
        {
            private int a, b, c;

            public Triangle(int a, int b, int c) //конструктор класса
            {
                this.a = a;
                this.b = b;
                this.c = c;
            }

            public int A { get => a; set => a = value; }
            public int B { get => b; set => b = value; }
            public int C { get => c; set => c = value; }

            public bool Exists => a + b > c && a + c > b && b + c > a;

            public void PrintSides()
            {
                Console.WriteLine($"Стороны треугольника: a = {a}, b = {b}, c = {c}");
            }

            public int Perimeter() => a + b + c;

            public double Area()
            {
                double s = Perimeter() / 2.0;
                return Math.Sqrt(s * (s - a) * (s - b) * (s - c));
            }

            public int this[int index]// Индексатор для обращения к полям
            { get 
                { switch (index) 
                    { case 0: return a; 
                        case 1: return b; 
                        case 2: return c; 
                        default: throw new IndexOutOfRangeException("Индекс должен быть 0, 1 или 2"); 
                    } 
                } 
                set { 
                    switch (index) { 
                        case 0: a = value; break; 
                        case 1: b = value; break; 
                        case 2: c = value; break; 
                        default: throw new IndexOutOfRangeException("Индекс должен быть 0, 1 или 2"); 
                    } 
                } 
            }

            public static Triangle operator ++(Triangle t) => new Triangle(t.a + 1, t.b + 1, t.c + 1);
            public static Triangle operator --(Triangle t) => new Triangle(t.a - 1, t.b - 1, t.c - 1);
            public static Triangle operator *(Triangle t, int scalar) => new Triangle(t.a * scalar, t.b * scalar, t.c * scalar);
            public static bool operator true(Triangle t) => t.Exists;
            public static bool operator false(Triangle t) => !t.Exists;
        }

        static void Main(string[] args) //добавила метод с использованием класса
        {
            Console.WriteLine("Введите длины сторон треугольника:");

            int a = ReadSide("a");
            int b = ReadSide("b");
            int c = ReadSide("c");

            Triangle t = new Triangle(a, b, c);

            t.PrintSides();
            Console.WriteLine($"Существует ли треугольник: {(t.Exists ? "Да" : "Нет")}");

            if (t)
            {
                Console.WriteLine($"Периметр: {t.Perimeter()}");
                Console.WriteLine($"Площадь: {t.Area():F2}");
            }

            Console.WriteLine("\nУвеличим стороны на 1:");
            Triangle t2 = ++t;
            t2.PrintSides();

            Console.WriteLine("\nУмножим стороны на 2:");
            Triangle t3 = t2 * 2;
            t3.PrintSides();

            Console.WriteLine("\nИзменим сторону 0 на 10 через индексатор:");
            t3[0] = 10;
            t3.PrintSides();
        }

        static int ReadSide(string name)
        {
            int value;
            while (true)
            {
                Console.Write($"Введите сторону {name}: ");
                if (int.TryParse(Console.ReadLine(), out value) && value > 0)
                    return value;
                Console.WriteLine("Ошибка: введите положительное целое число.");
            }
        }
    }
}
