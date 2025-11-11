using System;
using System.Globalization;
using System.Reflection;
public class Program
{
    public static void Main()
    {
        const string MsgMenu = "MENU\n1.Excavar \n2.Mapa \n3.Salir";
        const string MsgInput = "Introduce una opcion : ";
        const string MsgError = "Formato incorrecto";
        const string MsgExit = "Saliendo..";
        const string MsgInputRow = "Introdueix la fila (1-10): ";
        const string MsgInputColumn = "Introdueix la columna(1 - 10)";
        const string Excavation = "Realitzant excavació en les coordenades ({0},{1})";
        const string ShowAttempts = "Tienes {0} intentos";
        const string MsgKo = "No hi ha res aquí :(!";
        const string MsgOk = "Has encontrado un tesoro";
        const string MsgNoAttemps = "Te has quedado sin intentos";
        const string ShowTreasure = "Has encontrado {0} tesoros";

        var random = new Random();
        char grass = '0';
        char treasure = '*';
        char[] mapObjects = { '*', '0' };
        int count = 0;

        char[,] map = new char[10, 10];
        int attempts = 3;
        bool validateInput = true;
        bool flag = true;
        int op = 0;
        int row;
        int column;

        for (int i = 0; i < map.GetLength(0); i++)
        {
            for (int j = 0; j < map.GetLength(1); j++)
            {
                map[i, j] = mapObjects[random.Next(2)];
            }
        }


        while (flag)
        {
            if (attempts == 0)
            {
                Console.WriteLine(MsgNoAttemps);
                Console.WriteLine(ShowTreasure, count);
                flag = false;
            }
            else
            {
                Console.WriteLine(MsgMenu);
                validateInput = Int32.TryParse(Console.ReadLine(), out op);
                if (validateInput)
                {


                    
                    switch (op)
                    {
                        case 1:
                            try
                            {
                                Console.WriteLine(ShowAttempts, attempts);
                                Console.WriteLine(MsgInputRow);
                                row = Int32.Parse(Console.ReadLine());
                                Console.WriteLine(MsgInputColumn);
                                column = Int32.Parse(Console.ReadLine());
                                Console.WriteLine(Excavation, row, column);

                                if (map[column - 1, row - 1] == grass)
                                {
                                    Console.WriteLine(MsgKo);
                                    attempts--;
                                }
                                else
                                {
                                    Console.WriteLine(MsgOk);
                                    count++;
                                    attempts--;

                                }


                            }
                            catch (FormatException ex)
                            {
                                Console.WriteLine(ex.Message);
                            }

                            break;

                        case 2:
                            Console.WriteLine(ShowAttempts, attempts);
                            for (int i = 0; i < map.GetLength(0); i++)
                            {
                                for (int j = 0; j < map.GetLength(1); j++)
                                {
                                    Console.Write(map[i, j]);
                                }
                                Console.WriteLine("");
                            }
                            attempts--;

                            break;

                        case 3:

                            Console.WriteLine(MsgExit);
                            flag = false;
                            break;
                    }
                }
                else
                 {
                    Console.WriteLine(MsgError); 
                }



            }
        }    

    }
}
