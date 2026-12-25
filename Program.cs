#region task 1
/*
  IAnimal adli interface yarat. Icerisinde MakeSound() metodu olsun.
  Dog class-i bu interface-i implement etsin ve ekrana "Dog Barks" yazdirsin
*/

//using System;
//IAnimal dog = new Dog();
//dog.MakeSound();

//interface IAnimal
//{
//    void MakeSound();
//}

//class Dog : IAnimal
//{
//    public void MakeSound()
//    {
//        Console.WriteLine("Dog barks");
//    }
//}
#endregion

#region task 2
/*
   IVehicle interface-i yarat.
   Icerisinde Start() ve Stop() metodlari olsun.
   Car classinda bu metodlari implement et.
*/

//using System;

//IVehicle car = new Car();
//car.Start();
//car.Stop();

//interface IVehicle
//{
//    void Start();
//    void Stop();
//}
//class Car : IVehicle
//{
//    public void Start()
//    {
//        Console.WriteLine("Car started");
//    }
//    public void Stop()
//    {
//        Console.WriteLine("Car stopped");
//    }
//}
#endregion

#region task 3
/*
   IPerson interface-i yarat.
   Icerisinde GetInfo metodu olsun.
   Student ve Teacher class-lari bu interface-i implement etsin. Her biri oz melumatini ekrana cixarsin
*/

//using System;
//IPerson student = new Student();
//IPerson teacher = new Teacher();

//student.GetInfo();
//teacher.GetInfo();

//interface IPerson
//{
//    void GetInfo();
//}
//class Student : IPerson
//{
//    public void GetInfo()
//    {
//        Console.WriteLine("Student: Eldar, 21 yas, Computer Science");
//    }
//}

//class Teacher : IPerson
//{
//    public void GetInfo()
//    {
//        Console.WriteLine("Teacher: Orxan, 28 yas, C# dersi deyir");
//    }
//}

#endregion

#region task 4
/*
   IShape interface-i yarat.
   Icerisindfe CalculateArea() metodu olsun.
   Circle ve Rectangle class-larinda saheni hesabla
*/

//using System;

//Console.Write("Radius daxil et: ");
//double radius = Convert.ToDouble(Console.ReadLine());

//Console.Write("Width daxil et: ");
//double width = Convert.ToDouble(Console.ReadLine());

//Console.Write("Height daxil et: ");
//double height = Convert.ToDouble(Console.ReadLine());

//IShape circle = new Circle(radius);
//IShape rectangle = new Rectangle(width, height);

//Console.WriteLine($"Circle sahəsi: {circle.CalculateArea():F2}");
//Console.WriteLine($"Rectangle sahəsi: {rectangle.CalculateArea():F2}");

//interface IShape
//{
//    double CalculateArea();
//}

//class Circle : IShape
//{
//    private double radius;

//    public Circle(double radius)
//    {
//        this.radius = radius;
//    }

//    public double CalculateArea()
//    {
//        return Math.PI * radius * radius;
//    }
//}

//class Rectangle : IShape
//{
//    private double width;
//    private double height;

//    public Rectangle(double width, double height)
//    {
//        this.width = width;
//        this.height = height;
//    }

//    public double CalculateArea()
//    {
//        return width * height;
//    }
//}
#endregion

#region task 5
/*
   ILogger interface-i yarat.
   Icerisinde CalculateArea() metodu olsun.
   ConsoleLogger class-i mesaji konsola cixarsin.
*/

//using System;
//ILogger logger = new ConsoleLogger();
//logger.Log("Proqram ise dusdu");

//interface ILogger
//{
//    void Log(string message);
//}
//class ConsoleLogger : ILogger
//{
//    public void Log(string message)
//    {
//        Console.WriteLine(message);
//    }
//}
#endregion

#region task 6
/*
   Calculator adli static class yarat.
   Icerisinde iki ededi toplayan Add() metodu olsun.
*/

//using System;

//Console.Write("Birinci ededi daxil et:  ");
//double a = Convert.ToDouble(Console.ReadLine());

//Console.Write("Ikinci ededi daxil et:  ");
//double b = Convert.ToDouble(Console.ReadLine());

//Console.WriteLine($"Cem: {Calculator.Add(a, b)}");

//static class Calculator
//{
//    public static double Add(double a, double b)
//    {
//        return a + b;
//    }
//}
#endregion

#region task 7
/*
   MathHelper adli static class yarat.
   Icerisinde Multiply(), Subtract() ve Divide() metodlari olsun.
*/

//using System;

//Console.Write("Birinci eded: ");
//double a = Convert.ToDouble(Console.ReadLine());

//Console.Write("İkinci eded: ");
//double b = Convert.ToDouble(Console.ReadLine());

//Console.WriteLine($"Vurma: {MathHelper.Multiply(a, b)}");
//Console.WriteLine($"Çıxma: {MathHelper.Subtract(a, b)}");

//if (b != 0)
//{
//    Console.WriteLine($"Bölme: {MathHelper.Divide(a, b)}");
//}
//else
//{
//    Console.WriteLine("0-a bölmek olmaz");
//}

//static class MathHelper
//{
//    public static double Multiply(double a, double b)
//    {
//        return a * b;
//    }

//    public static double Subtract(double a, double b)
//    {
//        return a - b;
//    }

//    public static double Divide(double a, double b)
//    {
//        return a / b;
//    }
//}
#endregion

#region task 8
/*
   Student class yarat. Name adi property, SchoolName ise static property olsun.
   Iki telene yarat ve mektebin adinin her ikisi ucun eyni oldugunu musahide et.
*/

//using System;

//Student.SchoolName = "1 nomreli mekteb";

//Student student1 = new Student();
//student1.Name = "Ayxan";

//Student student2 = new Student();
//student2.Name = "Orxan";

//Console.WriteLine($"{student1.Name} - {Student.SchoolName}");
//Console.WriteLine($"{student2.Name} - {Student.SchoolName}");

//Student.SchoolName = "2 nomreli mekteb";

//Console.WriteLine("Mektebin adi deyisildi");
//Console.WriteLine($"{student1.Name} - {Student.SchoolName}");
//Console.WriteLine($"{student2.Name} - {Student.SchoolName}");

//class Student
//{
//    public string Name { get; set; }
//    public static string SchoolName { get; set; }
//}
#endregion

#region task 9
/*
   Counter class-i yarat. Stativ Count deyiseni olsun.
   Her yeni obyekt yaradildiqda Count bir vahid artsin.
*/

//using System;

//Console.WriteLine($"Count: {Counter.Count}");

//Counter c1 = new Counter();
//Console.WriteLine($"Count: {Counter.Count}");

//Counter c2 = new Counter();
//Console.WriteLine($"Count: {Counter.Count}");

//Counter c3 = new Counter();
//Console.WriteLine($"Count: {Counter.Count}");

//class Counter
//{
//    public static int Count = 0;

//    public Counter()
//    {
//        Count++;
//    }
//}
#endregion

#region task 10
/*
   User class-i yarat.
   Static TotalUsers deyiseni olsun.
   Her yeni istifadeci yaradildiqda umumi istifadeci sayini artir.
*/

//using System;

//User user1 = new User("Ayxan");
//User user2 = new User("Orxan");
//User user3 = new User("Eli");

//Console.WriteLine($"Umumi istifadeci sayi: {User.TotalUsers}");

//class User
//{
//    public static int TotalUsers = 0;
//    public string Name { get; set;  }
//    public User(string name)
//    {
//        Name = name;
//        TotalUsers++;
//    }
//}
#endregion

#region task 11
/*
   Days0fWeek adli enum yarat. Heftenin 7 gununu elave et. Istifadeciden gunun nomresini al ve uygun gunu ekrana cixar.
*/

//using System;

//Console.Write("Günün nömresini daxil et (1-7): ");
//int number = Convert.ToInt32(Console.ReadLine());

//if (number >= 1 && number <= 7)
//{
//    DaysOfWeek day = (DaysOfWeek)number;
//    Console.WriteLine($"Gün: {day}");
//}
//else
//{
//    Console.WriteLine("Yanlış nömre");
//}

//enum DaysOfWeek
//{
//    Monday = 1,
//    Tuesday,
//    Wednesday,
//    Thursday,
//    Friday,
//    Saturday,
//    Sunday
//}
#endregion

#region task 12
/*
   Season adli enum yarat. Spring, Summer, Autumn, Winter deyerleri olsun. Istifadeci secim etdikde hemin feslin adini goster.
*/

//using System;

//enum Season
//{
//    Spring = 1,
//    Summer,
//    Autumn,
//    Winter
//}

//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine("1 - Spring");
//        Console.WriteLine("2 - Summer");
//        Console.WriteLine("3 - Autumn");
//        Console.WriteLine("4 - Winter");
//        Console.Write("Seçim et: ");
//        int choice = Convert.ToInt32(Console.ReadLine());

//        if (choice >= 1 && choice <= 4)
//        {
//            Season season = (Season)choice;
//            Console.WriteLine($"Seçilen fesil: {season}");
//        }
//        else
//        {
//            Console.WriteLine("Yanlış seçim");
//        }
//    }
//}
#endregion

#region task 13
/*
   TrafficLight enum-u yarat.
   Red, Yellow, Green deyerleri olsun.
   Switch istifade ederek her reng ucun uygun mesaj goster.
*/

//using System;

//enum TrafficLight
//{
//    Red = 1,
//    Yellow,
//    Green
//}
//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine("1 - Red");
//        Console.WriteLine("2 - Yellow");
//        Console.WriteLine("3 - Green");
//        Console.WriteLine("Reng sec:  ");
//        TrafficLight light = (TrafficLight)Convert.ToInt32(Console.ReadLine());

//        switch (light)
//        {
//            case TrafficLight.Red:
//                Console.WriteLine("Dayan!");
//                break;
//            case TrafficLight.Yellow:
//                Console.WriteLine("Hazır ol!");
//                break;
//            case TrafficLight.Green:
//                Console.WriteLine("Keç!");
//                break;
//            default:
//                Console.WriteLine("Yanlış seçim");
//                break;
//        }
//    }
//}
#endregion

#region task 14
/*
   Istifadeciden iki eded daxil etmesini iste
   Ededleri bir-birine bol
   Sifira bolme zamani yaranan xetani try-catch ile idare et
*/

//using System;

//try
//{
//    Console.Write("Birinci ədəd: ");
//    decimal a = Convert.ToDecimal(Console.ReadLine());

//    Console.Write("İkinci ədəd: ");
//    decimal b = Convert.ToDecimal(Console.ReadLine());

//    decimal result = a / b;
//    Console.WriteLine($"Nəticə: {result}");
//}
//catch (DivideByZeroException)
//{
//    Console.WriteLine("Sıfıra bölmək olmaz!");
//}
//catch (FormatException)
//{
//    Console.WriteLine("Yalnız ədəd daxil et!");
//}
#endregion

#region task 15
/*
   Istifadeciden yasini daxil etmesini iste.
   Eger duzgun ededleri daxil etmeyibse,
   FormatException xetasini tut
*/

//using System;

//try
//{
//    Console.Write("Yasinizi daxil edin: ");
//    int age = Convert.ToInt32(Console.ReadLine());

//    Console.WriteLine($"Sizin yasiniz: {age}");
//}
//catch (FormatException)
//{
//    Console.WriteLine("Yasi yalniz reqemle daxil edin!");
//}
#endregion