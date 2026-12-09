using System.Runtime.InteropServices;

class Program
{
    


    static void Main(string[] args)
    {
        //Question1();
        //Question2();
        //Question3();
        //Question4();
        //Question5();
        //Question6();
        //Question7();
        //Question8();
        //Question9();
        //Question10();
        //Question11();
        //Question12();
        //Question13();
        //Question14();
        //Question15();
    }

    static void Question1()
    {
        System.Console.WriteLine("Welcome to CSCI 1250!");
        System.Console.WriteLine("My motto is \"Practice makes progress.\"");
        System.Console.WriteLine("Time to write some code.");
    }

    static void Question2()
    {
        string itemName = "Notebook";
        int quantity = 3;
        double price = 2.49;
        bool inStock = true;

        System.Console.WriteLine($"Item: {itemName}");
        System.Console.WriteLine($"Quantity: {quantity}");
        System.Console.WriteLine($"Price: {price}");
        System.Console.WriteLine($"In stock: {inStock}");
    }
    

    static void Question3()
    {
        System.Console.Write("What is your name? ");
        string name = Console.ReadLine();

        System.Console.Write("How old are you? ");
        int age = int.Parse(System.Console.ReadLine());

        System.Console.WriteLine($"Hello, {name}! Next year you will be {age + 1}.");
    }

    static void Question4()
    {
        System.Console.Write("First whole number: ");
        int wholeNum = int.Parse(Console.ReadLine());

        System.Console.Write("Second whole number: ");
        int wholeNum2 = int.Parse(Console.ReadLine());

        System.Console.WriteLine($"{wholeNum} + {wholeNum2} = {wholeNum + wholeNum2}");
        System.Console.WriteLine($"{wholeNum} - {wholeNum2} = {wholeNum - wholeNum2}");
        System.Console.WriteLine($"{wholeNum} * {wholeNum2} = {wholeNum * wholeNum2}");
        System.Console.WriteLine($"{wholeNum} / {wholeNum2} = {wholeNum / wholeNum2}");
        System.Console.WriteLine($"{wholeNum} % {wholeNum2} = {wholeNum % wholeNum2}");

    }

    static void Question5()
    {
        System.Console.Write("Radius of the circle: ");
        double radius = double.Parse(Console.ReadLine());

        System.Console.WriteLine($"Area: {Math.Round(Math.PI * (Math.Pow(radius, 2)), 2)}");

    }


    static void Question6()
    {
        System.Console.Write("Enter your score: ");
    int score = int.Parse(Console.ReadLine());

    string grade;
    if (score >= 90)
    {
        grade = "A";
    }
    else if (score >= 80)
    {
        grade = "B";
    }
    else if (score >= 70)
    {
        grade = "C";
    }
    else if (score >= 60)
    {
        grade = "D";
    }
    else
    {
        grade = "F";
    }

    System.Console.WriteLine($"Your grade is {grade}.");
    }


    static void Question7()
    {
        System.Console.Write("Enter your age: ");
    int age = int.Parse(System.Console.ReadLine());

    if (age >= 13 && age <= 19)
      {
        System.Console.WriteLine("You are a teenager.");
      }
    else
      {
        System.Console.WriteLine("You are not a teenager.");
      }

    if (age < 12 || age >= 65)
      {
        System.Console.WriteLine("You get the discount ticket price.");
     }
    else
     {
        System.Console.WriteLine("You pay the regular ticket price.");
     }

    }




    static void Question8()

    {
    System.Console.Write("Enter the magic word: ");
    string word = System.Console.ReadLine();
    int attempts = 1;

    while (word != "please")
       {
        System.Console.Write("Try again: ");
        word = System.Console.ReadLine();
        attempts++;
       }

    System.Console.WriteLine($"Correct! It took you {attempts} attempts.");
    }


      static void Question9()
    {
    System.Console.Write("Enter a positive whole number: ");
    int n = int.Parse(System.Console.ReadLine());

    int sum = 0;
    for (int i = 1; i <= n; i++)
        {
        sum += i;
        }

    System.Console.WriteLine($"The sum of the numbers from 1 to {n} is {sum}.");
    }


    static void Question10()
    {
    string again;
    do
        {
        System.Console.Write("Enter a number: ");
        double num = double.Parse(System.Console.ReadLine());

        System.Console.WriteLine($"{num} doubled is {num * 2}.");

        System.Console.Write("Go again? (y/n): ");
        again = System.Console.ReadLine()!;
        } while (again == "y");

    System.Console.WriteLine("Goodbye!");
    }


    static void Question11()    
    {
    System.Console.Write("How many rows? ");
    int rows = int.Parse(System.Console.ReadLine());

    for (int i = 1; i <= rows; i++)
        {
        for (int r = 1; r <= i; r++)
            {
            System.Console.Write("*");
            }
        System.Console.WriteLine();
        }
    }

    static double CelsiusToFahrenheit(double celsius)
    {
    return celsius * 9 / 5 + 32;
    }

    static void Question12()
    {
    System.Console.Write("Temperature in Celsius: ");
    double celsius = double.Parse(System.Console.ReadLine());

    double fahrenheit = CelsiusToFahrenheit(celsius);
    System.Console.WriteLine($"{celsius} Celsius is {Math.Round(fahrenheit, 1)} Fahrenheit.");
    }




    static void Question13()
    {
    int[] numbers = new int[5];

    for (int i = 0; i < numbers.Length; i++)
        {
        System.Console.Write($"Enter number {i + 1}: ");
        numbers[i] = int.Parse(System.Console.ReadLine());
        }

    System.Console.WriteLine("In reverse order:");
    for (int i = numbers.Length - 1; i >= 0; i--)
        {
        System.Console.WriteLine(numbers[i]);
        }
    }



    static void Question14()
    {
    System.Console.Write("Enter a word: ");
    string word = System.Console.ReadLine();

    System.Console.WriteLine($"Length: {word.Length}");
    System.Console.WriteLine($"Uppercase: {word.ToUpper()}");
    System.Console.WriteLine($"First letter: {word[0]}");
    System.Console.WriteLine($"Last letter: {word[word.Length - 1]}");
    }



static void Question15()
{
    System.Console.Write("Favorite food 1: ");
    string food1 = System.Console.ReadLine();

    System.Console.Write("Favorite food 2: ");
    string food2 = System.Console.ReadLine();

    System.Console.Write("Favorite food 3: ");
    string food3 = System.Console.ReadLine();

    using (StreamWriter writer = new StreamWriter("foods.txt"))
    {
        writer.WriteLine(food1);
        writer.WriteLine(food2);
        writer.WriteLine(food3);
    }

    System.Console.WriteLine("Saved to foods.txt. Here is what the file contains:");

    using (StreamReader reader = new StreamReader("foods.txt"))
    {
        string line;
        while ((line = reader.ReadLine()) != null)
        {
            System.Console.WriteLine(line);
        }
    }
}



}