using System;

class Program
{

    static void Main()
    {

        bool repeat = true;

        while (repeat)
        {

            Console.Write("Input the value for X coordinate: ");
        int x = Convert.ToInt32(Console.ReadLine());

        Console.Write("Input the value for Y coordinate: ");
        int y = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine();
       

            if (x > 0 && y > 0)
            {
                Console.WriteLine($"The coordinate point ({x},{y}) lies in the First quadrant.");
            }
            else if (x < 0 && y > 0)
            {
                Console.WriteLine($"The coordinate point ({x},{y}) lies in the Second quadrant.");
            }
            else if (x < 0 && y < 0)
            {
                Console.WriteLine($"The coordinate point ({x},{y}) lies in the Third quadrant.");
            }
            else if (x > 0 && y < 0)
            {
                Console.WriteLine($"The coordinate point ({x},{y}) lies in the Fourth quadrant.");
            }
            else if (x == 0 && y == 0)
            {
                Console.WriteLine($"The coordinate point ({x},{y}) lies at the Origin.");
            }
            else if (x == 0)
            {
                Console.WriteLine($"The coordinate point ({x},{y}) lies on the Y-axis.");
            }
            else if (y == 0)
            {
                Console.WriteLine($"The coordinate point ({x},{y}) lies on the X-axis.");
            }

            Console.WriteLine("Would you like to repeat? Y/N");
            char choice = Console.ReadKey().KeyChar;
            Console.WriteLine("\n");

            if (choice != 'Y' && choice != 'y')
            {
                repeat = false; // exit loop
            }
        }
        Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }

    }

