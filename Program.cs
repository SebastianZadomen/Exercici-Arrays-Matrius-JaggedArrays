using System;
using System.Globalization;
using System.Reflection;
using System.Text;
public class Program
{
    public static void Main()
    {
        
        Console.OutputEncoding = Encoding.UTF8;


        const string MsgMapU = "Tropas";
        const string MsgMapB = "Mapa";
        const string MsgRegions = "Region";

        string[] mapUnidimensional = new string[10];
        string[,] mapBidimensional = new string[5,5];
        string[][] regions = { 
        new string[4],
        new string[2],
        new string[3],
        };
        Console.WriteLine(MsgMapU);
        for (int i = 0; i < mapUnidimensional.Length; i++)
        {
            if (i % 2 == 0)
            {
                mapUnidimensional[i] = "🛡️";
            }
            else
            {
                mapUnidimensional[i] = "⚔️";
            }
        }
        for (int i = 0; i < mapUnidimensional.Length; i++)
        {
            Console.Write(mapUnidimensional[i]);
        }
        Console.WriteLine("");
        Console.WriteLine(MsgMapB);
        for (int i = 0; i < mapBidimensional.GetLength(0); i++)
        {
            for (int j = 0; j < mapBidimensional.GetLength(0); j++)
            {
                if (i % 2 == 0 && j % 2 == 0)
                {
                    mapBidimensional[i, j] = "🗼";
                }
                else if (i % 2 == 1 && j % 2 == 1)
                {
                    mapBidimensional[i, j] = "🕳️";
                }
                else
                {
                    mapBidimensional[i, j] = "🌿";
                }
            }
        }

        for (int i = 0; i < mapBidimensional.GetLength(0); i++)
        {
            for (int j = 0; j < mapBidimensional.GetLength(1); j++)
            {
                Console.Write(mapBidimensional[i, j]);
            }
            Console.WriteLine("");
        }
        Console.WriteLine(MsgRegions);
        for (int i = 0; i < regions.Length; i++)
        {
            for (int j = 0; j < regions[i].Length; j++)
            {
                if (i % 2 == 0 && j % 2 == 0)
                {
                    regions[i][j] = "💎";
                }
                else if (i % 2 == 1 && j % 2 == 1)
                {
                    regions[i][j] = "➖";
                }
                else
                {
                    regions[i][j] = " ";
                }

            }
        }

        for (int i = 0; i < regions.Length; i++)
        {
            for (int j = 0; j < regions[i].Length; j++)
            {
                Console.Write(regions[i][j]);

            }
            Console.WriteLine("");
        }


    }
}
