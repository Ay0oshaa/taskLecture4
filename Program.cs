using System;
using System.Collections.Generic;

namespace taskLecture4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>();
            char choice;

            do
            {
                ShowMenu();
                choice = Char.ToUpper(Console.ReadLine()[0]);
                Console.WriteLine();

                switch (choice)
                {
                    case 'P':
                        PrintNumbers(numbers);
                        break;
                    case 'A':
                        AddNumber(numbers);
                        break;
                    case 'M':
                        DisplayMean(numbers);
                        break;
                    case 'S':
                        DisplaySmallest(numbers);
                        break;
                    case 'L':
                        DisplayLargest(numbers);
                        break;
                    case 'F':
                        FindNumber(numbers);
                        break;
                    case 'C':
                        ClearList(numbers);
                        break;
                    case 'Q':
                        Console.WriteLine("Exiting program...");
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }

            } while (choice != 'Q');
        }
        static bool IsListEmpty(List<int> numbers)
        {
            if (numbers.Count == 0)
            {
                Console.WriteLine("The list is empty.");
                return true;
            }
            return false;
        }


        static void ShowMenu()
        {
            Console.WriteLine("\nMain Menu");
            Console.WriteLine("P - Print numbers");
            Console.WriteLine("A - Add a number");
            Console.WriteLine("M - Display mean of the numbers");
            Console.WriteLine("S - Display the smallest number");
            Console.WriteLine("L - Display the largest number");
            Console.WriteLine("F - Find a number");
            Console.WriteLine("C - Clear the whole list");
            Console.WriteLine("Q - Quit");
            Console.Write("Enter your choice: ");
        }

        static void PrintNumbers(List<int> numbers)
        {
            if (IsListEmpty(numbers))
                return;

            Console.Write("Numbers: ");
            for (int i = 0; i < numbers.Count; i++)
            {
                Console.Write(numbers[i]);
                if (i != numbers.Count - 1)
                    Console.Write("  ");
            }
            Console.WriteLine();
        }

        static void AddNumber(List<int> numbers)
        {
            Console.Write("Enter number to add: ");
            int num = Convert.ToInt32(Console.ReadLine());
            numbers.Add(num);
            Console.WriteLine($"{num} added.");
        }

        static void DisplayMean(List<int> numbers)
        {
            if (IsListEmpty(numbers))
                return;

            double sum = 0;
            for (int i = 0; i < numbers.Count; i++)
            {
                sum += numbers[i];
            }

            double mean = sum / numbers.Count;
            Console.WriteLine("Mean = " + mean);
        }

        static void DisplaySmallest(List<int> numbers)
        {
            if (IsListEmpty(numbers))
                return;

            int smallest = numbers[0];
            for (int i = 1; i < numbers.Count; i++)
            {
                if (numbers[i] < smallest)
                    smallest = numbers[i];
            }
            Console.WriteLine("Smallest number = " + smallest);
        }

        static void DisplayLargest(List<int> numbers)
        {
            if (IsListEmpty(numbers))
                return;

            int largest = numbers[0];
            for (int i = 1; i < numbers.Count; i++)
            {
                if (numbers[i] > largest)
                    largest = numbers[i];
            }
            Console.WriteLine("Largest number = " + largest);
        }

        static void FindNumber(List<int> numbers)
        {
            if (IsListEmpty(numbers))
                return;

            Console.Write("Enter number to find: ");
            int target = Convert.ToInt32(Console.ReadLine());
                bool found = false;
                for (int i = 0; i < numbers.Count; i++)
                {
                    if (numbers[i] == target)
                    {
                        found = true;
                        break;
                    }
                }

                if (found)
                    Console.WriteLine($"{target} is in the list.");
                else
                    Console.WriteLine($"{target} not found.");
        }

        static void ClearList(List<int> numbers)
        {
            numbers.Clear();
            Console.WriteLine("List cleared.");
        }
    }
}

