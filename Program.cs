using System;
using System.Reflection;
public class Program
{
    public static void Main()
    {
        const string MsgMenu = "Choose an option:\n1- Llistar pokémons\n0- Exit";
        const string MsgExit = "leaving...";
        const string MsgReleaseOp = "Which Pokémon do you want to release? Enter the index :";
        const string Msgliberated = "You released {0}";
        const string MsgValidate = "The index {0} is empty.There's no Pokémon in that slot to release.";

        int option = 0;
        int optionRelease;
        string[] listPokemon = { "Pikachu", "Charmander", "Squirtle", "Bulbasaur", "Eevee", "Jigglypuff", "Meowth", "Psyduck", "Snorlax", "Gengar", "Machop", "Magikarp", "Vulpix", "Onix", "Abra" };
        bool flag = true;

        while (flag)
        {
            Console.WriteLine(MsgMenu);
            option = Convert.ToInt32(Console.ReadLine());
            switch (option)
            {
                case 1:
                    for (int i = 1; i <= listPokemon.Length; i++)
                    {
                        Console.WriteLine($"{i}. {listPokemon[i-1]}"); 

                    }
                    Console.WriteLine(MsgReleaseOp);
                    optionRelease = Convert.ToInt32(Console.ReadLine());
                    if (optionRelease > 0 && optionRelease <= listPokemon.Length )
                    {
                        if (listPokemon[optionRelease - 1] == "Empty")
                        {
                            Console.WriteLine(MsgValidate, optionRelease);
                        }
                        else
                        { 
                        Console.WriteLine(Msgliberated, listPokemon[optionRelease - 1]);
                        listPokemon[optionRelease-1] = "Empty";
                        }
                    }

                    break;
                case 0:
                    Console.WriteLine(MsgExit);
                    flag = false;
                    break;
            }
        }

    }
}
