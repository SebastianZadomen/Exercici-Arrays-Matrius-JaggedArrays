using System;
using System.Reflection;
public class Program
{
    public static void Main()
    {
        const string Space = " ";
        var random = new Random();
        int[] chainRandom = new int[10];
        int numGenerate;

        for (int i = 0; i < chainRandom.Length; i++)
        {
            numGenerate = random.Next(1, 9);
            chainRandom[i] = numGenerate;
            Console.Write($"{chainRandom[i]} ");
        }
        Console.WriteLine(Space);
        for (int j = chainRandom.Length-1; j >= 0; j--)
        {
            Console.Write($"{chainRandom[j]} ");
        }
    }
}
