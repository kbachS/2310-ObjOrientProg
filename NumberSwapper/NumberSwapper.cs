using System;

public class NumberSwapper
{
    public static void Main(string[] args)
    {
        int[] numbers = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };   //Array of 0 - 9 instead of cards
        int[] swaps = { 4, 3, 2, 1 };                       // Replace this with 4, 3, 2, 1; Then with 3, 3, 2, 4 or whatever else

        Console.WriteLine("Original Table:");
        PrintNumbers(numbers);
        Console.WriteLine();

        for (int i = 0; i < swaps.Length; i++)              //Swap using the position of the times it has already swapped
        {
            Swap(numbers, i, swaps[i]);
            Console.WriteLine($"After swap {i + 1} with N = {swaps[i]}:");
            PrintNumbers(numbers);
            Console.WriteLine();
        }
    }

    public static void Swap(int[] tab, int pos1, int pos2)  //Same function from Shuffle() to swap cards
    {
        int temp = tab[pos1];
        tab[pos1] = tab[pos2];
        tab[pos2] = temp;
    }

    public static void PrintNumbers(int[] tab)              //Set up table format
    {
        Console.WriteLine(string.Join(", ", tab));
    }
}
