namespace Week5Assignment._5._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Display individual digits of a number:");
            Program.DisplayDigits(1234);
            Console.WriteLine("\n\nCalculate the sum of the diagonal elements of a matrix:");
            SumDiagonal(new int[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } });
        }

        //disply indivdual digits af a number using recursion
        public static void DisplayDigits(int num)
        {


            if (num >= 10)
            {
                DisplayDigits(num / 10);
            }

            Console.Write((num % 10) + " ");

        }
        
    public static void SumDiagonal(int[,] matrix)
        {
            int sum = 0;

       
            ///
            //matrix = new int[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };

            for (int i = 0; i < matrix.GetLength(0); i++)
            { 
                sum += matrix[i, i]; 
            }
            Console.WriteLine($"The sum of the diagonal elements is: {sum}");
        }
    } }

