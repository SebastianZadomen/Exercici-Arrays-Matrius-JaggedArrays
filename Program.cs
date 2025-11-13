using System;
using System.Globalization;
using System.Reflection;
public class Program
{
    public static void Main()
    {
        const int MatchMax = 5;
        const string Into = "Player\t\tMatch1\tMatch2\tMatch3\tMatch4\tMatch5";        
        const string Line = "-----------------------------------------------------";

        string[] player = { "ShadowWolf", "PixelNinja", "CyberMage", "DragonSlayer" };
        int[,] kills = new int[player.Length,MatchMax];
        int count = 0;

        var random = new Random();
        int numGenerate;

        for (int i = 0; i < kills.GetLength(0); i++)
        {
            for(int j = 0; j<kills.GetLength(1);j++)
            {
                numGenerate = random.Next(0, 10);
                kills[i, j] = numGenerate;
            }
        }
        Console.WriteLine(Into);
        Console.WriteLine(Line);
        for (int i = 0; i < kills.GetLength(0); i++)
        {
            Console.Write(player[i]);
            for (int j = 0; j < kills.GetLength(1); j++)
            {
                Console.Write(" \t{0}", kills[i,j]);
            }
            Console.WriteLine("");
        }
        Console.WriteLine(Line);

    }
}
