using System;
using System.Reflection;
public class Program
{
    public static void Main()
    {
        const string MsgInput = "Intoduce un numero:";
        const string Space = " ";
        const string MsgResult = "El numero {0} aparece : {1}";
        const string MsgStart = "Se han generado tus numeros ";
        const string MsgChainResult = "Numeros ordenadors: ";
        const string MsgError = "El valor introducido no cumple con el formato.";
        const string MsgKo = "El numero {0} no ha sido encontrado";
        var random = new Random();
        int[] chainRandom = new int[10];
        int count  = 0;
        int numGenerate;
        int numUser = 0;
        int numSave = 0;

        Console.WriteLine(MsgStart);
        for (int i = 0; i < chainRandom.Length; i++)
        {
            numGenerate = random.Next(1, 9);
            chainRandom[i] = numGenerate;
            Console.Write($"{chainRandom[i]} ");
        }
        Console.WriteLine(Space);
        for (int j = 0; j < chainRandom.Length; j++)
        {
            for (int k = 0; k < chainRandom.Length - 1; k++)
            {
                if (chainRandom[k] > chainRandom[k + 1])
                {
                    numSave = chainRandom[k + 1];
                    chainRandom[k+1] = chainRandom[k];
                    chainRandom[k] = numSave;
                }

            }
        }
        Console.WriteLine(MsgInput);
        bool flag = Int32.TryParse(Console.ReadLine(), out numUser);
        if(flag)
        {
            Console.WriteLine(MsgChainResult);

            for (int i = 0; i < chainRandom.Length; i++)
            {
                
                Console.Write($"{chainRandom[i]} ");
                if (chainRandom[i] == numUser)
                {
                    count++;
                }
            }
            Console.WriteLine(Space);
            if (count > 0)
            {
             

                Console.WriteLine(MsgResult, numUser, count);
            }
            else
            {
                Console.WriteLine(MsgKo,numUser);
            }

        }
        else {
            Console.WriteLine(MsgError);
        }
    }
}
