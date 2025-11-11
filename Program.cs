using System;
using System.Reflection;
public class Program
{
    public static void Main()
    {
        const string Into = "Nombre\tNivel Minimo\tPoder\tPeso (kg)\tCosto ($)\tisRareItem\tRareType";
        const string Row = "{0}\t\t{1}\t{2}\t{3}\t{4}\t{5}\t\t{6}";
        string[] nameItems = {"Espasa", "Escut", "Poció", "Arc"};
        var random = new Random();
        int[] nivel = new int[nameItems.Length];
        int[] poder = new int[nameItems.Length];
        float[] pes = new float[nameItems.Length];
        float[] price = new float[nameItems.Length];
        bool[] isRare = new bool[nameItems.Length];
        string[] rareType = new string[nameItems.Length];
        string[] type = { "Comun","Legendario","Raro", "Ordinario" };


        for (int i = 0; i < nameItems.Length; i++)
        {
            nivel[i] = random.Next(1,10);
            poder[i] = random.Next(100, 500);
            pes[i] = (float)random.NextDouble()*100;
            price[i] = (float)random.NextDouble();
            isRare[i] = random.Next(2) == 1;
            if (!isRare[i])
            {
                rareType[i] = type[3];
            }
            else
            {
                rareType[i] = type[random.Next(0, 2)];
            }
        }

        Console.WriteLine(Into);
        for (int i = 0; i < nameItems.Length; i++) 
        { 
            Console.WriteLine(Row, nameItems[i], nivel[i], poder[i], pes[i], price[i], isRare[i], rareType[i]);
        }




     }
}
