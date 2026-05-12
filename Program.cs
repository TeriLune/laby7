using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    class Sumator
    {
        private int[] Liczby;

        public Sumator(int[] liczby)
        {
            Liczby = liczby;
        }

        public int Suma()
        {
            return Liczby.Sum();
        }

        public int SumaPodziel3()
        {
            return Liczby.Where(x => x % 3 == 0).Sum();
        }

        public int IleElementow()
        {
            return Liczby.Length;
        }

        public void WypiszWszystkie()
        {
            foreach (int liczba in Liczby)
            {
                Console.Write(liczba + " ");
            }

            Console.WriteLine();
        }

        public void WypiszZakres(int lowIndex, int highIndex)
        {
            for (int i = lowIndex; i <= highIndex; i++)
            {
                if (i >= 0 && i < Liczby.Length)
                {
                    Console.Write(Liczby[i] + " ");
                }
            }

            Console.WriteLine();
        }
    }

    class Person
    {
        public string Imie;
        public string Nazwisko;
        public string Pesel;
        public int RokUrodzenia;
        public string Plec;

        public Person(
            string imie,
            string nazwisko,
            string pesel,
            int rokUrodzenia,
            string plec
        )
        {
            Imie = imie;
            Nazwisko = nazwisko;
            Pesel = pesel;
            RokUrodzenia = rokUrodzenia;
            Plec = plec;
        }

        public virtual void Show()
        {
            Console.WriteLine(
                $"{Imie} {Nazwisko} | {Pesel} | {RokUrodzenia} | {Plec}"
            );
        }
    }

    class Student : Person
    {
        public string NumerLegitymacji;
        public string Klasa;

        public Student(
            string imie,
            string nazwisko,
            string pesel,
            int rokUrodzenia,
            string plec,
            string numerLegitymacji,
            string klasa
        )
            : base(imie, nazwisko, pesel, rokUrodzenia, plec)
        {
            NumerLegitymacji = numerLegitymacji;
            Klasa = klasa;
        }

        public override void Show()
        {
            base.Show();
            Console.WriteLine($"Legitymacja: {NumerLegitymacji} | Klasa: {Klasa}");
        }
    }

    class Teacher : Person
    {
        public string Tytul;

        public Teacher(
            string imie,
            string nazwisko,
            string pesel,
            int rokUrodzenia,
            string plec,
            string tytul
        )
            : base(imie, nazwisko, pesel, rokUrodzenia, plec)
        {
            Tytul = tytul;
        }

        public override void Show()
        {
            base.Show();
            Console.WriteLine($"Tytul: {Tytul}");
        }
    }

    class IOString
    {
        private string Text;

        public void GetString()
        {
            Console.Write("Podaj tekst: ");
            Text = Console.ReadLine();
        }

        public void PrintString()
        {
            Console.WriteLine(Text.ToUpper());
        }

        public void IsPalindrome()
        {
            string reversed = new string(Text.Reverse().ToArray());

            if (Text.ToLower() == reversed.ToLower())
            {
                Console.WriteLine("Palindrom");
            }
            else
            {
                Console.WriteLine("Nie jest palindromem");
            }
        }
    }

    abstract class Animal
    {
        public string Name;
        public string Sound;

        public virtual string Describe()
        {
            return "Not much is known about this animal!";
        }

        public void ShowSound()
        {
            Console.WriteLine($"{Name} wydaje dzwiek: {Sound}");
        }
    }

    class Dog : Animal
    {
        public override string Describe()
        {
            return "Dog is a domestic animal.";
        }
    }

    class Cat : Animal
    {
        public override string Describe()
        {
            return "Cat likes sleeping.";
        }
    }

    class Cow : Animal
    {
        public override string Describe()
        {
            return "Cow gives milk.";
        }
    }

    interface Shape
    {
        void Draw();
    }

    class Rectangle : Shape
    {
        protected int Width;
        protected int Height;

        public Rectangle(int width, int height)
        {
            Width = width;
            Height = height;
        }

        public virtual void Draw()
        {
            for (int i = 0; i < Height; i++)
            {
                for (int j = 0; j < Width; j++)
                {
                    Console.Write("* ");
                }

                Console.WriteLine();
            }
        }
    }

    class Triangle : Shape
    {
        private int Height;

        public Triangle(int height)
        {
            Height = height;
        }

        public void Draw()
        {
            for (int i = 1; i <= Height; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    Console.Write("* ");
                }

                Console.WriteLine();
            }
        }
    }

    class Square : Rectangle
    {
        public Square(int side)
            : base(side, side) { }
    }

    static void Zadanie1()
    {
        Sumator sumator = new Sumator(new int[] { 1, 2, 3, 4, 5, 6, 9 });

        Console.WriteLine($"Suma: {sumator.Suma()}");
        Console.WriteLine($"Suma podzielnych przez 3: {sumator.SumaPodziel3()}");
        Console.WriteLine($"Liczba elementow: {sumator.IleElementow()}");

        sumator.WypiszWszystkie();

        sumator.WypiszZakres(2, 10);
    }

    static void Zadanie2()
    {
        List<Person> persons = new List<Person>
        {
            new Person("Jan", "Kowalski", "12345678901", 1990, "M")
        };

        List<Student> students = new List<Student>
        {
            new Student(
                "Anna",
                "Nowak",
                "11111111111",
                2002,
                "K",
                "S123",
                "3A"
            )
        };

        List<Teacher> teachers = new List<Teacher>
        {
            new Teacher(
                "Piotr",
                "Wisniewski",
                "22222222222",
                1980,
                "M",
                "mgr inz"
            )
        };

        Console.WriteLine("\nPersons:");
        foreach (Person person in persons)
        {
            person.Show();
        }

        Console.WriteLine("\nStudents:");
        foreach (Student student in students)
        {
            student.Show();
        }

        Console.WriteLine("\nTeachers:");
        foreach (Teacher teacher in teachers)
        {
            teacher.Show();
        }
    }

    static void Zadanie3()
    {
        IOString io = new IOString();

        io.GetString();
        io.PrintString();
        io.IsPalindrome();
    }

    static void Zadanie4()
    {
        Dog dog = new Dog();
        Cat cat = new Cat();
        Cow cow = new Cow();

        dog.Name = "Dog";
        cat.Name = "Cat";
        cow.Name = "Cow";

        Console.Write("Dzwiek psa: ");
        dog.Sound = Console.ReadLine();

        Console.Write("Dzwiek kota: ");
        cat.Sound = Console.ReadLine();

        Console.Write("Dzwiek krowy: ");
        cow.Sound = Console.ReadLine();

        Console.WriteLine(dog.Describe());
        Console.WriteLine(cat.Describe());
        Console.WriteLine(cow.Describe());

        dog.ShowSound();
        cat.ShowSound();
        cow.ShowSound();
    }

    static void Zadanie5()
    {
        Rectangle rectangle = new Rectangle(5, 3);
        Triangle triangle = new Triangle(5);
        Square square = new Square(4);

        Console.WriteLine("\nRectangle:");
        rectangle.Draw();

        Console.WriteLine("\nTriangle:");
        triangle.Draw();

        Console.WriteLine("\nSquare:");
        square.Draw();
    }

    static void Main()
    {
        Zadanie1();
        Zadanie2();
        Zadanie3();
        Zadanie4();
        Zadanie5();
    }
}