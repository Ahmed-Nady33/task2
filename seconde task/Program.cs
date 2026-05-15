
List<int> numbers = new List<int>();

char choice;

do
{
    Console.Clear();

    Console.WriteLine("P - Print numbers");
    Console.WriteLine("A - Add a number");
    Console.WriteLine("M - Display mean of the numbers");
    Console.WriteLine("S - Display the smallest number");
    Console.WriteLine("L - Display the largest number");
    Console.WriteLine("F - Find a number");
    Console.WriteLine("C - Clear the whole list");
    Console.WriteLine("Q - Quit");

    Console.Write("\nEnter your choice: ");

    choice = Convert.ToChar(Console.ReadLine().ToUpper());

    switch (choice)
    {
        case 'P':

            if (numbers.Count == 0)
            {
                Console.WriteLine("[] - The list is empty");
            }
            else
            {
                Console.Write("[ ");

                for (int i = 0; i < numbers.Count; i++)
                {
                    Console.Write(numbers[i] + " ");
                }

                Console.WriteLine("]");
            }

            break;

        case 'A':

            Console.Write("Enter a number: ");

            int addNumber = Convert.ToInt32(Console.ReadLine());

            numbers.Add(addNumber);

            Console.WriteLine($"{addNumber} added");

            break;

        case 'M':

            if (numbers.Count == 0)
            {
                Console.WriteLine("Unable to calculate mean - no data");
            }
            else
            {
                int sum = 0;

                for (int i = 0; i < numbers.Count; i++)
                {
                    sum += numbers[i];
                }

                double mean = (double)sum / numbers.Count;

                Console.WriteLine($"Mean = {mean}");
            }

            break;

        case 'S':

            if (numbers.Count == 0)
            {
                Console.WriteLine("Unable to determine smallest number");
            }
            else
            {
                int smallest = numbers[0];

                for (int i = 1; i < numbers.Count; i++)
                {
                    if (numbers[i] < smallest)
                    {
                        smallest = numbers[i];
                    }
                }

                Console.WriteLine($"Smallest number = {smallest}");
            }

            break;

        case 'L':

            if (numbers.Count == 0)
            {
                Console.WriteLine("Unable to determine largest number");
            }
            else
            {
                int largest = numbers[0];

                for (int i = 1; i < numbers.Count; i++)
                {
                    if (numbers[i] > largest)
                    {
                        largest = numbers[i];
                    }
                }

                Console.WriteLine($"Largest number = {largest}");
            }

            break;

        case 'F':

            if (numbers.Count == 0)
            {
                Console.WriteLine("The list is empty");
            }
            else
            {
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
                {
                    Console.WriteLine($"{target} was found");
                }
                else
                {
                    Console.WriteLine($"{target} was NOT found");
                }
            }

            break;

        case 'C':

            numbers.Clear();

            Console.WriteLine("List cleared");

            break;

        case 'Q':

            Console.WriteLine("Goodbye...");
            break;

        default:

            Console.WriteLine("Unknown selection, please try again");

            break;
    }

    if (choice != 'Q')
    {
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }

} while (choice != 'Q');