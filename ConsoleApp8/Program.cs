        List<int> numbers = new List<int>();
        string choice;

        do
        {
            Console.WriteLine(" Main Menu");
            Console.WriteLine("P - Print numbers");
            Console.WriteLine("A - Add a number");
            Console.WriteLine("M - Display mean of the numbers");
            Console.WriteLine("S - Display the smallest number");
            Console.WriteLine("L - Display the largest number");
            Console.WriteLine("F - Find a number");
            Console.WriteLine("C - Clear the whole list");
            Console.WriteLine("Q - Quit");
            Console.Write("Enter your choice: ");
            choice = Console.ReadLine().ToUpper();

            switch (choice)
            {
                case "P":
                    if (numbers.Count > 0)
                        Console.WriteLine("Numbers: " + string.Join(", ", numbers));
                    else
                        Console.WriteLine("The list is empty.");
                    break;

                case "A":
                    Console.Write("Enter a number to add: ");
                    if (int.TryParse(Console.ReadLine(), out int num))
                    {
                        numbers.Add(num);
                        Console.WriteLine($"{num} added.");
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a valid integer.");
                    }
                    break;

                case "M":
                    if (numbers.Count > 0)
                        Console.WriteLine("Mean: " + numbers.Average());
                    else
                        Console.WriteLine("The list is empty.");
                    break;

                case "S":
                    if (numbers.Count > 0)
                        Console.WriteLine("Smallest number: " + numbers.Min());
                    else
                        Console.WriteLine("The list is empty.");
                    break;

                case "L":
                    if (numbers.Count > 0)
                        Console.WriteLine("Largest number: " + numbers.Max());
                    else
                        Console.WriteLine("The list is empty.");
                    break;

                case "F":
                    Console.Write("Enter a number to find: ");
                    if (int.TryParse(Console.ReadLine(), out int search))
                    {
                        if (numbers.Contains(search))
                            Console.WriteLine($"{search} is in the list.");
                        else
                            Console.WriteLine($"{search} is not in the list.");
                    }
                    else
                    {
                        Console.WriteLine("Invalid input.");
                    }
                    break;

                case "C":
                    numbers.Clear();
                    Console.WriteLine("The list has been cleared.");
                    break;

                case "Q":
                    Console.WriteLine("Quit");
                    break;

             
            }

        } 
    }
}