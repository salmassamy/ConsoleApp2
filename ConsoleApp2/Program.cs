namespace ConsoleApp2
{
    internal class Program
    { 
        static void Main()
        {
            #region  q1
            //Console.Write("Enter a number: ");
            //int num1 = int.Parse(Console.ReadLine());
            //if (num1 % 3 == 0 && num1 % 4 == 0)
            //    Console.WriteLine("Yes");
            //else
            //    Console.WriteLine("No");
            #endregion

            #region q2
            //Console.Write("Enter an integer: ");
            //int num2 = int.Parse(Console.ReadLine());
            //if (num2 < 0)
            //    Console.WriteLine("negative");
            //else
            //    Console.WriteLine("positive");
            #endregion

            #region q3
            //Console.Write("Enter 3 numbers separated by space: ");
            //string[] input3 = Console.ReadLine().Split(' ');
            //int a = int.Parse(input3[0]);
            //int b = int.Parse(input3[1]);
            //int c = int.Parse(input3[2]);
            //Console.WriteLine("Max element = " + Math.Max(a, Math.Max(b, c)));
            //Console.WriteLine("Min element = " + Math.Min(a, Math.Min(b, c)));
            #endregion

            #region q4
            //Console.Write("Enter an integer: ");
            //int num4 = int.Parse(Console.ReadLine());
            //Console.WriteLine(num4 % 2 == 0 ? "Even" : "Odd");
            #endregion

            #region q5

            #endregion

            #region q6
            //Console.Write("Enter a number: ");
            //int num6 = int.Parse(Console.ReadLine());
            //for (int i = 1; i <= num6; i++)
            //    Console.Write(i + " ");
            //Console.WriteLine();
            #endregion

            #region q7
            //Console.Write("Enter a number: ");
            //int num7 = int.Parse(Console.ReadLine());
            //for (int i = 1; i <= 12; i++)
            //    Console.Write(num7 * i + " ");
            //Console.WriteLine();
            #endregion

            #region q8
            //Console.Write("Enter a number: ");
            //int num8 = int.Parse(Console.ReadLine());
            //for (int i = 2; i <= num8; i += 2)
            //    Console.Write(i + " ");
            //Console.WriteLine();
            #endregion

            #region q9
            //Console.Write("Enter base and power: ");
            //string[] input9 = Console.ReadLine().Split(' ');
            //int baseNum = int.Parse(input9[0]);
            //int power = int.Parse(input9[1]);
            //Console.WriteLine(Math.Pow(baseNum, power));
            #endregion

            #region q10
            //Console.WriteLine("Enter 5 marks separated by space:");
            //int[] marks = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
            //int total = marks.Sum();
            //double average = total / 5.0;
            //Console.WriteLine($"Total marks = {total}");
            //Console.WriteLine($"Average Marks = {average}");
            //Console.WriteLine($"Percentage = {average}");
            #endregion

            #region q11
            //Console.Write("Enter month number: ");
            //int month = int.Parse(Console.ReadLine());
            //int days = DateTime.DaysInMonth(2025, month);
            //Console.WriteLine("Days in Month: " + days);
            #endregion

            #region q12 - Calculator
            //Console.Write("Enter two numbers: ");
            //string[] calc = Console.ReadLine().Split(' ');
            //double n1 = double.Parse(calc[0]);
            //double n2 = double.Parse(calc[1]);
            //Console.Write("Enter operator (+ - * /): ");
            //char op = Console.ReadLine()[0];
            //double result = op switch
            //{
            //    '+' => n1 + n2,
            //    '-' => n1 - n2,
            //    '*' => n1 * n2,
            //    '/' => n2 != 0 ? n1 / n2 : double.NaN,
            //    _ => 0
            //};
            //Console.WriteLine("Result = " + result);
            #endregion

            #region q13
            //Console.Write("Enter a string: ");
            //string str13 = Console.ReadLine();
            //Console.WriteLine(new string(str13.Reverse().ToArray()));
            #endregion

            #region q14
            //Console.Write("Enter an integer: ");
            //string str14 = Console.ReadLine();
            //Console.WriteLine(new string(str14.Reverse().ToArray()));
            #endregion

            #region q15
            //Console.Write("Enter start: ");
            //int start = int.Parse(Console.ReadLine());
            //Console.Write("Enter end: ");
            //int end = int.Parse(Console.ReadLine());
            //for (int i = start; i <= end; i++)
            //{
            //    bool prime = i > 1;
            //    for (int j = 2; j <= Math.Sqrt(i); j++)
            //        if (i % j == 0) { prime = false; break; }
            //    if (prime) Console.Write(i + " ");
            //}
            //Console.WriteLine();
            #endregion

            #region q16

            #endregion

            #region q18
            //Console.Write("Enter hours taken: ");
            //double hours = double.Parse(Console.ReadLine());
            //if (hours >= 2 && hours < 3) Console.WriteLine("Highly efficient");
            //else if (hours >= 3 && hours < 4) Console.WriteLine("Increase speed");
            //else if (hours >= 4 && hours < 5) Console.WriteLine("Training required");
            //else if (hours >= 5) Console.WriteLine("Leave company");
            #endregion

            #region q19
            //Console.Write("Enter size n: ");
            //int n = int.Parse(Console.ReadLine());
            //for (int i = 0; i < n; i++)
            //{
            //    for (int j = 0; j < n; j++)
            //        Console.Write(i == j ? "1 " : "0 ");
            //    Console.WriteLine();
            //}
            #endregion

            #region q20
            //Console.Write("Enter array elements: ");
            //int[] arr20 = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
            //Console.WriteLine("Sum = " + arr20.Sum());
            #endregion

            #region q21

            #endregion

            #region q22
            //Console.Write("Enter array: ");
            //int[] arr22 = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
            //foreach (var g in arr22.GroupBy(x => x))
            //    Console.WriteLine($"{g.Key} occurs {g.Count()} times");
            #endregion

            #region q23
            //Console.Write("Enter array: ");
            //int[] arr23 = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
            //Console.WriteLine("Max = " + arr23.Max());
            //Console.WriteLine("Min = " + arr23.Min());
            #endregion

            #region q24
            //Console.Write("Enter array: ");
            //int[] arr24 = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
            //int secondLargest = arr24.Distinct().OrderByDescending(x => x).Skip(1).FirstOrDefault();
            //Console.WriteLine("Second largest = " + secondLargest);
            #endregion

            #region q25
            #endregion

            #region 26
            #endregion

            #region q27
            Console.Write("Enter array: ");
            int[] arr27 = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
            Array.Reverse(arr27);
            Console.WriteLine("Reversed array: " + string.Join(" ", arr27));
            #endregion
        }
    }

}
