namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question_1
            //we can optimize the bubble sort algorithm by checking if no any swap happened during any of the rotations we 
            // can stop the loop as this means that the array is already sorted and no need to complete the loop.

            //Ex.(N.B bubble sort opptimized algorithm made in helper class)

            //int[] numbers = { 1, 2, 8, 9, 10, 4, 5, 6 };

            //foreach (int number in numbers)
            //{
            //    Console.WriteLine(number);
            //}

            //Helper<int>.BubbleSort(numbers);
            //Console.WriteLine("--------------After Sort------------");

            //foreach (int number in numbers)
            //{
            //    Console.WriteLine(number);
            //}
            #endregion

            #region Question_2
            var range = new Range<int>(14, 20);
            Console.WriteLine(range.IsInRange(16));
            Console.WriteLine(range.Length());


            #endregion
        }
    }
}
