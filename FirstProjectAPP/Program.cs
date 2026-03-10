// Task1
// void PrintNumbers(int n)
// {
//     if (n == 0) return;
//     PrintNumbers(n - 1);
//     Console.Write(n + " ");
// }

// int n = Convert.ToInt32(Console.ReadLine());
// PrintNumbers(n);

// Task2
// void PrintReverse(int n)
// {
//     if (n == 0) return;
//     Console.Write(n + " ");
//     PrintReverse(n - 1);
// }

// int n = Convert.ToInt32(Console.ReadLine());
// PrintReverse(n);

// Task3
// int Sum(int n)
// {
//     if (n == 1) return 1;
//     return n + Sum(n - 1);
// }

// int n = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(Sum(n));

// Task4
// void DisplayDigits(int n)
// {
//     if (n == 0) return;
//     DisplayDigits(n / 10);
//     Console.Write(n % 10 + " ");
// }

// int n = Convert.ToInt32(Console.ReadLine());
// DisplayDigits(n);

// Task5
// int CountDigits(int n)
// {
//     if (n == 0) return 0;
//     return 1 + CountDigits(n / 10);
// }
// int n = Convert.ToInt32(Console.ReadLine());
// if (n == 0) Console.WriteLine(1);
// else Console.WriteLine(CountDigits(Math.Abs(n)));

// Task6
// void PrintEven(int start, int end)
// {
//     if (start > end) return;
//     if (start % 2 == 0) Console.Write(start + " ");
//     PrintEven(start + 1, end);
// }

// void PrintOdd(int start, int end)
// {
//     if (start > end) return;
//     if (start % 2 != 0) Console.Write(start + " ");
//     PrintOdd(start + 1, end);
// }

// string[] input = Console.ReadLine().Split();
// int val1 = int.Parse(input[0]);
// int val2 = int.Parse(input[1]);

// Console.WriteLine("All even numbers from " + val1 + " to " + val2 + " are :");
// PrintEven(val1, val2);

// Console.WriteLine("\nAll odd numbers from " + val1 + " to " + val2 + " are :");
// PrintOdd(val1, val2);