using System;
public class Program
{
    public static void Main()
    {
        var randon = new Random();
        int[] numValidate = new int[20];
        string resultEven = " ";
        string resultOdd = " ";


        for (int i = 0; i < 20; i++)
        { 
            int numRandom = randon.Next(0,100);
            numValidate[i] = numRandom;
        }
        for (int i = 0; i < numValidate.Length; i++)
        {
            if (numValidate[i] % 2 == 0)
            {
                resultEven = resultEven + " " + numValidate[i];
            }
            else
            {
                resultOdd = resultOdd + " " + numValidate[i];
            }
        }
        Console.WriteLine($"Numeros par : {resultEven}");
        Console.WriteLine($"Numeros impar : {resultOdd}");


    }
}
