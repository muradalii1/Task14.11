//using System;

//enum Currency
//{
//    Usd, 
//    Eur, 
//    Try  
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        double result = Exchange(Currency.Usd, 2);
//        Console.WriteLine(result);
//    }

//    public static double Exchange(Enum currencyEnum, double azn)
//    {

//        if (currencyEnum.GetType() != typeof(Currency))
//            throw new ArgumentException("Göndərilən enum Currency tipində olmalıdır!");


//        Currency currency = (Currency)currencyEnum;


//        double usdRate = 0.59;
//        double eurRate = 0.55;
//        double tryRate = 1.90;


//        return currency switch
//        {
//            Currency.Usd => azn * usdRate,
//            Currency.Eur => azn * eurRate,
//            Currency.Try => azn * tryRate,
//            _ => throw new Exception("Düzgün valyuta deyil!")
//        };
//    }
//}
//task2
//public class Kelvin
//{
//    public double Degree { get; set; }

//    public Kelvin(double degree)
//    {
//        Degree = degree;
//    }
//}

//public class Celsius
//{
//    public double Degree { get; set; }

//    public Celsius(double degree)
//    {
//        Degree = degree;
//    }


//    public static implicit operator Kelvin(Celsius c)
//    {

//        return new Kelvin(c.Degree + 273);
//    }
//}
//task3
//using System;

//class Program
//{
//    static void Main(string[] args)
//    {
//        while (true)
//        {
//            Console.WriteLine("===== MENU =====");
//            Console.WriteLine("1. Square");
//            Console.WriteLine("2. Rectangular");
//            Console.WriteLine("0. Quit");
//            Console.Write("Seçim edin: ");

//            string choice = Console.ReadLine();

//            switch (choice)
//            {
//                case "1":
//                    RunSquare();
//                    break;

//                case "2":
//                    RunRectangular();
//                    break;

//                case "0":
//                    Console.WriteLine("Proqram sonlandırıldı.");
//                    return;

//                default:
//                    Console.WriteLine("Yanlış seçim!");
//                    break;
//            }

//            Console.WriteLine();
//        }
//    }

//    static void RunSquare()
//    {
//        Console.Write("Kvadratın tərəfi: ");
//        double side = double.Parse(Console.ReadLine());

//        Square square = new Square(side);
//        Console.WriteLine($"Square Area = {square.CalcArea()}");
//    }

//    static void RunRectangular()
//    {
//        Console.Write("Dikdörtgen genişlik (width): ");
//        double width = double.Parse(Console.ReadLine());

//        Console.Write("Dikdörtgen uzunluq (length): ");
//        double length = double.Parse(Console.ReadLine());

//        Rectangular rect = new Rectangular(width, length);
//        Console.WriteLine($"Rectangular Area = {rect.CalcArea()}");
//    }
//}
