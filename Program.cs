using System;
using System.Globalization;
using System.Reflection;
public class Program
{
    public static void Main()
    {
        const int MatchMax = 5;
        const string ShowPlayer = "{0}: ";        
        const string ShowAvg = " ----> Average:{0}";
        const string MsgGlobal = "Total global de punts del torneig: {0}";

        string[] player = { "LunaBlade", "IronFist", "ShadowNova", "PixelMage" };

        int[][] score = new int [][]{
            new int[3],
            new int[5],
            new int[2],
            new int[4]
        };
        int count = 0;
        int globalResult = 0;
        float average = 0;

        var random = new Random();
        int numGenerate;

        for (int i = 0; i < score.Length; i++)
        {
            for(int j = 0; j< score[i].Length;j++)
            {
                numGenerate = random.Next(0, 100);
                score[i][j] = numGenerate;
            }
        }

        for (int i = 0; i < score.Length; i++)
        {
            average = 0;
            Console.WriteLine(ShowPlayer, player[i]);
            count = 0;
            for (int j = 0; j < score[i].Length; j++)
            {
                Console.Write(" {0}",score[i][j]);
                average = average + score[i][j];
                count++;
            }
            globalResult = globalResult + (int)average;
            average = average / count;
            
            Console.WriteLine(ShowAvg, average);
        }
        Console.WriteLine(MsgGlobal, globalResult);

    }
}
