using static System.Console;
using static System.ConsoleColor;
using static System.ConsoleKey;
using static System.Threading.Thread;
using static System.Math;
using System.Threading;
using System.Data.Common;

class Program
{
    public struct Unit
    {
        public int id { get; set; }
        public string role { get; set; }
        public string icon { get; set; }
        public int health { get; set; }
        public int attack { get; set; }
        public int deffense { get; set; }
        public int range { get; set; }
        public int speed { get; set; }
        public int energy { get; set; }
        public int morale { get; set; }
        public int level { get; set; }
        public int capacity { get; set; }
        public bool loyal { get; set; }
        public int row { get; set; }
        public int col { get; set; }
    };
    static Unit standardInfantryUnit = new Unit() { icon = "S", role = "Foot Soldier", health = 20, attack = 2, deffense = 2, range = 1, speed = 2, energy = 10, morale = 1, level = 1, capacity = 1 };
    static Unit standardArcheryUnit = new Unit() { icon = "A", role = "Archer", health = 5, attack = 1, deffense = 1, range = 4, speed = 1, energy = 5, morale = 1, level = 1, capacity = 1 };
    static Unit standardCavalryUnit = new Unit() { icon = "K", role = "Knight", health = 25, attack = 3, deffense = 3, range = 1, speed = 5, energy = 20, morale = 1, level = 1, capacity = 2 };
    public struct Army
    {
        public int id { get; set; }
        public List<Unit> units;
        public int row { get; set; }
        public int col { get; set; }
        public int cohesion { get; set; }
        public int morale { get; set; }
        public int level { get; set; }
        public int maintenance { get; set; }
        public int capacity { get; set; }
        public bool loyal { get; set; }
    };
    static string[] standardArmiesList = ["Infantry", "Archery", "Cavalry"];
    public struct General
    {
        public int id { get; set; }
        public string name { get; set; }
        public string icon { get; set; }
        public List<Army> armies;
        public int level { get; set; }
        public int money { get; set; }
        public int capacity { get; set; }
    };
    public struct King
    {
        public int id { get; set; }
        public List<General> generals;
    };
    static List<King> kingsList = new List<King>();
    static int height = 30; static int length = 30;
    static bool[,] shadowGround = new bool[height, length];
    static string[,] battleGround = new string[height, length];

    static void Main(string[] args)
    {
        Clear();

        initialize_battleGround();

        // initialize player king and select starting general
        King king = new King() { id = 0, generals = new List<General>() };
        king.generals.Add(choose_starting_general_menu(ref king));
        kingsList.Add(king);
        General currentGeneral = kingsList[0].generals[0];

        // initialize enemy king and enemy general to attach enemy armies to
        King enemyKing = new King() { id = 1, generals = new List<General>() };
        General enemyGeneral = new General() { id = 0, armies = new List<Army>() };
        enemyKing.generals.Add(enemyGeneral);
        kingsList.Add(enemyKing);

        // assign loyal armies to player's starting general
        assign_armies_to_general(ref currentGeneral);

        // armies deployer menu loop
        armies_deployer_menu(ref currentGeneral);

        // start battle menu loop
        play_battle_menu();
    }

    static General choose_starting_general_menu(ref King king)
    {
        General[] startingGeneralsArr = new General[3];
        List<int> titleAvOps = new();

        for (int i = 0; i < 3; i++)
        {
            string generalName = generate_random_general_name(titleAvOps);
            General currGeneral = new General() { name = generalName, armies = new List<Army>() };
            startingGeneralsArr[i] = currGeneral;
        }

        return pick_starting_general(startingGeneralsArr);
    }

    static string generate_random_general_name(List<int> titleAvOps)
    {
        string? generalName;

        int title, place;
        string[] generalTitles = ["Duke", "Margrabe", "Voivode"];
        string[][] generalPlaces = [["Yorkshire", "Acquitaine", "Parma"], ["Saxony", "Austria", "Bohemia"], ["Belgrade", "Wallachia", "Kosovo"]];

        do
        {
            title = Random.Shared.Next(0, 3);
            place = Random.Shared.Next(0, 3);
        } while (titleAvOps.Contains(title));

        generalName = $"{generalTitles[title]} of {generalPlaces[title][place]}";

        titleAvOps.Add(title);

        return generalName;
    }

    static General pick_starting_general(General[] startingGeneralsArr)
    {
        ConsoleKeyInfo playerOption; int pointerIndex = 0; string pointerIcon = "-->";

        do
        {
            Clear();
            WriteLine("Which General will you trust your armies to: \n");

            for (int currGen = 0; currGen < startingGeneralsArr.Length; currGen++)
            {
                if (currGen == pointerIndex)
                {
                    ForegroundColor = DarkBlue;
                    Write($"{pointerIcon} ");
                    BackgroundColor = Gray; Write($"{startingGeneralsArr[currGen].name}");
                    ResetColor();
                }
                else
                {
                    Write($"{startingGeneralsArr[currGen].name}  ".PadLeft(startingGeneralsArr[currGen].name.Length + 6));
                }
            }

            WriteLine();
            playerOption = ReadKey();

            switch (playerOption.Key)
            {
                case A:
                case S:
                case LeftArrow:
                case DownArrow:
                    pointerIndex--;
                    if (pointerIndex < 0) pointerIndex = startingGeneralsArr.Length - 1;
                    break;

                case D:
                case W:
                case RightArrow:
                case UpArrow:
                    pointerIndex++;
                    if (pointerIndex == startingGeneralsArr.Length) pointerIndex = 0;
                    break;

                default:
                    if (playerOption.Key != Enter)
                    {
                        ForegroundColor = Red;
                        Write($"\n~ '{playerOption.KeyChar}' is an invalid entry. Try again");
                        ResetColor();
                        Thread.Sleep(1250);
                    }
                    break;
            }

        } while (playerOption.Key != Enter);

        WriteLine();
        Write($"You have chosen the {startingGeneralsArr[pointerIndex].name}\n(press any key to assign armies to your general)");
        string? lineHolder = ReadLine();

        return startingGeneralsArr[pointerIndex];
    }

    static void assign_armies_to_general(ref General general)
    {
        Clear();
        int armiesNum, pointerIndex = 0;
        string? playerRequiredArmies, pointerIcon = "-->";
        ConsoleKeyInfo playerOption;
        int infArmies = 0, archArmies = 0, cavArmies = 0, footSoldiers = 0, archers = 0, knights = 0;

        Write($"How many armies for the {general.name}?: ");
        playerRequiredArmies = ReadLine();

        while (!int.TryParse(playerRequiredArmies, out armiesNum) || armiesNum <= 0)
        {
            Clear();
            ForegroundColor = Red;
            Write("~ Only numbers allowed greater than 0. Try again: ");
            ResetColor();
            playerRequiredArmies = ReadLine();
        }

        do
        {
            Clear();
            WriteLine($"{armiesNum} armies left. Attach one more to the {general.name}:\n");

            for (int currArmy = 0; currArmy < standardArmiesList.Length; currArmy++)
            {
                if (currArmy == pointerIndex)
                {
                    ForegroundColor = DarkBlue;
                    Write($"{pointerIcon} ");
                    BackgroundColor = Gray; Write($"{standardArmiesList[currArmy]}");
                    ResetColor();
                }
                else
                {
                    Write($"{standardArmiesList[currArmy]}  ".PadLeft(standardArmiesList[currArmy].Length + 6));
                }
            }

            WriteLine();
            playerOption = ReadKey();

            switch (playerOption.Key)
            {
                case A:
                case S:
                case LeftArrow:
                case DownArrow:
                    pointerIndex--;
                    if (pointerIndex < 0) pointerIndex = standardArmiesList.Length - 1;
                    break;

                case D:
                case W:
                case RightArrow:
                case UpArrow:
                    pointerIndex++;
                    if (pointerIndex == standardArmiesList.Length) pointerIndex = 0;
                    break;

                default:
                    if (playerOption.Key != Enter)
                    {
                        ForegroundColor = Red;
                        Write($"\n~ '{playerOption.KeyChar}' is an invalid entry. Try again");
                        ResetColor();
                        Thread.Sleep(1250);
                    }
                    else
                    {
                        army_attaching_interface(ref general, standardArmiesList[pointerIndex]);
                        armiesNum--;
                    }
                    break;
            }
        } while (armiesNum > 0);

        Clear();

        for (int i = 0; i < general.armies.Count; i++)
        {
            string currArmyString = general.armies[i].units[0].icon;

            switch (currArmyString)
            {
                case "S": infArmies++; break;
                case "A": archArmies++; break;
                case "K": cavArmies++; break;
            }

            for (int j = 0; j < general.armies[i].units.Count; j++)
            {
                string currUnitIcon = general.armies[i].units[j].icon;

                switch (currUnitIcon)
                {
                    case "S": footSoldiers++; break;
                    case "A": archers++; break;
                    case "K": knights++; break;
                }
            }
        }

        WriteLine($"The {general.name} is in comand of:\n");
        WriteLine($"-> {infArmies} Infantry armies, totalling {footSoldiers} Foot Soldiers\n-> {archArmies} Archery armies, totalling {archers} Archers\n-> {cavArmies} Cavalry armies, totalling {knights} Knights\n");
        WriteLine("(Press any key to deploy your armies on the battlefield)");
        string? lineHolder = ReadLine();
    }

    static void army_attaching_interface(ref General general, string armyType)
    {
        Army army = new Army() { units = new List<Unit>(), loyal = true };
        int i;

        if (general.armies.Count == 0)
        {
            i = 0;
        }
        else
        {
            i = general.armies.Count;
        }

        for (int j = 0; j < 6; j++)
        {
            switch (armyType)
            {
                case "Infantry":
                    Unit infantry = standardInfantryUnit;
                    infantry.loyal = true;
                    army.units.Add(infantry);
                    break;
                case "Archery":
                    Unit archer = standardArcheryUnit;
                    archer.loyal = true;
                    army.units.Add(archer);
                    break;
                case "Cavalry":
                    Unit knight = standardCavalryUnit;
                    knight.loyal = true;
                    army.units.Add(knight);
                    break;
            }
        }

        army.id = i;
        general.armies.Add(army);
    }

    static void initialize_battleGround()
    {
        for (int row = 0; row < battleGround.GetLength(0); row++)
        {
            for (int col = 0; col < battleGround.GetLength(1); col++)
            {
                battleGround[row, col] = " ";
            }
        }
    }

    static void armies_deployer_menu(ref General general)
    {
        for (int i = 0; i < general.armies.Count; i++)
        {
            Army currArmy = general.armies[i];
            int row = 15, col = 0; char userEntry; bool validArmyPosition;

            do
            {
                shadow_ground_setter(row, col);
                validArmyPosition = print_battle_deployer(ref currArmy);
                WriteLine($"{general.armies.Count - i} armies left to deploy. Locate currently selected army on the battlefiled.");
                userEntry = read_player_option(ref row, ref col);

                if (!validArmyPosition && userEntry == '\r')
                {
                    ForegroundColor = Red;
                    Write("\n~ Invalid position, unable to deploy there");
                    ResetColor();
                    Sleep(1850);
                }

            } while (userEntry != '\r' || !validArmyPosition);

            deploy_current_army_to_battleground(row, col, ref currArmy);
            general.armies[i] = currArmy;
        }

        deploy_enemy_armies();
    }

    static void shadow_ground_setter(int row, int col) // row and col modifiers need to be adjusted based on player decision
    {
        for (int i = 0; i < shadowGround.GetLength(0); i++)
        {
            for (int j = 0; j < shadowGround.GetLength(1); j++)
            {
                shadowGround[i, j] = false;
            }
        }

        int k = 0, l; bool finished = false;

        while (k < shadowGround.GetLength(0) && !finished)
        {
            l = 0;

            while (l < shadowGround.GetLength(1) && !finished)
            {
                if (k == row && l == col)
                {
                    for (int r = k; r < (k + 2); r++)
                    {
                        for (int f = l; f < (l + 3); f++)
                        {
                            shadowGround[r, f] = true;
                        }
                    }

                    finished = true;
                }

                l++;
            }

            k++;
        }

        WriteLine();
    }

    static bool print_battle_deployer(ref Army currArmy)
    {
        Clear();

        set_fog_of_war();

        bool validPosition = true;
        int unitNum = 0, i = 15, j;

        while (i < battleGround.GetLength(0))
        {
            j = 0;

            while (j < battleGround.GetLength(1))
            {
                if (shadowGround[i, j] == true)
                {
                    if (battleGround[i, j] == " ")
                    {
                        Write($"|");
                        BackgroundColor = Green;
                        Write($"{currArmy.units[unitNum].icon}");
                        unitNum++;
                        ResetColor();
                    }
                    else
                    {
                        Write($"|");
                        BackgroundColor = Red;
                        Write($"{currArmy.units[unitNum].icon}");
                        unitNum++;
                        ResetColor();
                        validPosition = false;
                    }
                }
                else
                {
                    Write($"|{battleGround[i, j]}");
                }

                j++;
            }

            Write("|\n");
            i++;
        }
        WriteLine();

        return validPosition;
    }

    static void set_fog_of_war()
    {
        BackgroundColor = DarkGray;

        for (int i = 0; i < 15; i++)
        {
            for (int j = 0; j < battleGround.GetLength(1); j++)
            {
                Write($"|{battleGround[i, j]}");
            }

            Write("|\n");
        }

        ResetColor();
    }

    static char read_player_option(ref int row, ref int col)
    {
        Write("(Press 'AWSD' to move on the map, or press 'Enter' to deploy the army)");

        ConsoleKeyInfo playerOption = ReadKey();

        switch (playerOption.KeyChar)
        {
            case 'w': row--; break;
            case 's': row++; break;
            case 'a': col--; break;
            case 'd': col++; break;
            default:
                if (playerOption.KeyChar != '\r')
                {
                    ForegroundColor = Red;
                    Write("\n~ Invalid entry. Follow the instructions above");
                    ResetColor();
                    Sleep(1850);
                }
                break;
        }

        keep_allied_army_within_battleground(ref row, ref col);

        return playerOption.KeyChar;
    }

    static void keep_allied_army_within_battleground(ref int row, ref int col) // row and col modifiers need to be coordinated/adjusted to armies height and length
    {
        if (row < 15) row = 15;
        if (col < 0) col = 0;

        if ((row + 1) >= battleGround.GetLength(0)) row = battleGround.GetLength(0) - 2;
        if ((col + 2) >= battleGround.GetLength(1)) col = battleGround.GetLength(1) - 3;
    }

    static void deploy_current_army_to_battleground(int row, int col, ref Army currArmy) // row and col modifiers need to be adjusted based on player decision
    {
        currArmy.row = row;
        currArmy.col = col;

        int currUnit = 0;

        for (int auxRow = row; auxRow < (row + 2); auxRow++)
        {
            for (int auxCol = col; auxCol < (col + 3); auxCol++)
            {
                Unit unit = currArmy.units[currUnit];
                unit.row = auxRow;
                unit.col = auxCol;
                currArmy.units[currUnit] = unit;
                battleGround[auxRow, auxCol] = currArmy.units[currUnit].icon;
                currUnit++;
            }
        }
    }

    static void deploy_enemy_armies()
    {
        int row, col;
        bool validPosition;
        int enemyArmiesNum; string? userInput;

        Clear();
        Write("How many enemy armies? (at least 1): ");
        userInput = ReadLine();

        while (!int.TryParse(userInput, out enemyArmiesNum) || enemyArmiesNum < 1)
        {
            Clear();
            Write("Only numbers allowed, and at least 1 enemy army: ");
            userInput = ReadLine();
        }

        for (int currArmy = 0; currArmy < enemyArmiesNum; currArmy++)
        {
            // initialize an enemy army with basic properties
            Army enemyArmy = new Army() { id = currArmy, units = new List<Unit>(), loyal = false };
            // fill enemy army with enemy units
            for (int currUnit = 0; currUnit < 6; currUnit++)
            {
                Unit currEnemyUnit = standardInfantryUnit;
                currEnemyUnit.loyal = false;
                enemyArmy.units.Add(currEnemyUnit);
            }
            // make sure the enemy army coordinates would be valid and inside the matrix
            do
            {
                row = Random.Shared.Next(0, 16);
                col = Random.Shared.Next(0, battleGround.GetLength(1) - 2);
                keep_enemy_army_within_battleground(ref row, ref col);
                validPosition = check_valid_enemy_army_position(row, col);
            } while (!validPosition);

            // assign reference row and col coordinates to enemy army
            enemyArmy.row = row;
            enemyArmy.col = col;
            // add enemy army to enemy general of enemy king
            kingsList[1].generals[0].armies.Add(enemyArmy);

            // assign enemy army units icons to battleground matrix
            int enemyUnit = 0;

            for (int auxRow = row; auxRow < (row + 2); auxRow++)
            {
                for (int auxCol = col; auxCol < (col + 3); auxCol++)
                {
                    Unit unit = enemyArmy.units[enemyUnit];
                    unit.row = auxRow;
                    unit.col = auxCol;
                    enemyArmy.units[enemyUnit] = unit;
                    battleGround[auxRow, auxCol] = enemyArmy.units[enemyUnit].icon;
                    enemyUnit++;
                }
            }
        }
    }

    static void keep_enemy_army_within_battleground(ref int row, ref int col) // needs to be modifyed to adjust modifiers to player options
    {
        if (row < 0) row = 0;
        if (col < 0) col = 0;

        if ((row + 1) >= 15) row = 13;
        if ((col + 2) >= battleGround.GetLength(1)) col = battleGround.GetLength(1) - 3;
    }

    static bool check_valid_enemy_army_position(int row, int col)
    {
        int auxRow = row, auxCol = col;

        for (; auxRow < (row + 2); auxRow++)
        {
            for (; auxCol < (col + 3); auxCol++)
            {
                if (battleGround[auxRow, auxCol] != " ")
                {
                    return false;
                }
            }
        }

        return true;
    }

    static void play_battle_menu()
    {
        bool battleEnded = false;
        ConsoleKeyInfo playerOption;

        // separate generals from their kings for an easier handling inside the function
        General playerGeneral = kingsList[0].generals[0];
        General enemyGeneral = kingsList[1].generals[0];

        // iniialize starting player army row and col to highlight
        int highlightedArmyIndex = 0;
        int signaledRow = playerGeneral.armies[highlightedArmyIndex].row;
        int signaledCol = playerGeneral.armies[highlightedArmyIndex].col;

        /// battle loop
        do
        {
            print_battleGround_status(signaledRow, signaledCol, ref playerGeneral, ref enemyGeneral);

            print_selected_army_stats(signaledRow, signaledCol, ref playerGeneral);

            playerOption = read_player_battle_option(ref signaledRow, ref signaledCol, ref highlightedArmyIndex, playerGeneral.armies.Count, ref playerGeneral);

            /*while (playerOption.Key == Enter && playerOption.Key != Delete)
            {
                show_selected_army_movements();
                //playerOption = read_player_army_option();
            }*/

        } while (!battleEnded);

        //print_battleGround_status(signaledRow, signaledCol, ref playerGeneral, ref enemyGeneral);

        /// update the generals' latest state into their respective kings
        kingsList[0].generals[0] = playerGeneral;
        kingsList[1].generals[0] = enemyGeneral;
    }

    static void print_battleGround_status(int signaledRow, int signaledCol, ref General playerGeneral, ref General enemyGeneral) // signaled row and col needs to be update to allow for player option
    {
        Clear();

        for (int row = 0; row < battleGround.GetLength(0); row++)
        {
            for (int col = 0; col < battleGround.GetLength(1); col++)
            {
                if (battleGround[row, col] != " ")
                {
                    if (check_unit_loyalty(row, col, ref playerGeneral, ref enemyGeneral))
                    {
                        if (row >= signaledRow && row < (signaledRow + 2) && col >= signaledCol && col < (signaledCol + 3))
                        {
                            BackgroundColor = White;
                            Write("|");
                            ForegroundColor = Blue;
                            Write($"{battleGround[row, col]}");
                            ResetColor();
                        }
                        else
                        {
                            Write("|");
                            ForegroundColor = Blue;
                            Write($"{battleGround[row, col]}");
                            ResetColor();
                        }
                    }
                    else
                    {
                        Write("|");
                        ForegroundColor = Red;
                        Write($"{battleGround[row, col]}");
                        ResetColor();
                    }
                }
                else
                {
                    Write($"|{battleGround[row, col]}");
                }
            }
            Write("|\n");
        }
    }

    static bool check_unit_loyalty(int row, int col, ref General playerGeneral, ref General enemyGeneral)
    {
        bool result = true;
        int j;

        for (int i = 0; i < playerGeneral.armies.Count; i++)
        {
            j = 0;

            while (j < playerGeneral.armies[i].units.Count)
            {
                if (playerGeneral.armies[i].units[j].row == row && playerGeneral.armies[i].units[j].col == col)
                {
                    result = playerGeneral.armies[i].units[j].loyal;
                    return result;
                }

                j++;
            }
        }

        for (int i = 0; i < enemyGeneral.armies.Count; i++)
        {
            j = 0;

            while (j < enemyGeneral.armies[i].units.Count)
            {
                if (enemyGeneral.armies[i].units[j].row == row && enemyGeneral.armies[i].units[j].col == col)
                {
                    result = enemyGeneral.armies[i].units[j].loyal;
                    return result;
                }

                j++;
            }
        }

        return result;
    }

    static void print_selected_army_stats(int signaledRow, int signaledCol, ref General playerGeneral)
    {
        int i = 0;

        while (playerGeneral.armies[i].row != signaledRow && playerGeneral.armies[i].col != signaledCol)
        {
            i++;
        }

        Army highlightedArmy = playerGeneral.armies[i];

        WriteLine($"MORALE: {highlightedArmy.morale}\tCOHESION: {highlightedArmy.cohesion}\tLEVEL: {highlightedArmy.level}\n");
    }

    static ConsoleKeyInfo read_player_battle_option(ref int signaledRow, ref int signaledCol, ref int highlightedArmyIndex, int generalArmiesCount, ref General playerGeneral)
    {
        ConsoleKeyInfo playerOption;

        Write("Press 'Enter' to select the currently highlighted amry, or press 'AWSD' to highlight other armies");
        playerOption = ReadKey();

        switch (playerOption.Key)
        {
            case A: case W: highlightedArmyIndex--; break;
            case D: case S: highlightedArmyIndex++; break;
        }

        // make the armies list jump from end to beggining and viseversa if need be
        if (highlightedArmyIndex < 0)
        {
            highlightedArmyIndex = generalArmiesCount - 1;
        }
        else if (highlightedArmyIndex >= generalArmiesCount)
        {
            highlightedArmyIndex = 0;
        }

        signaledRow = playerGeneral.armies[highlightedArmyIndex].row;
        signaledCol = playerGeneral.armies[highlightedArmyIndex].col;

        return playerOption;
    }

    static void show_selected_army_movements()
    {

    }

    /*static ConsoleKeyInfo read_player_army_option()
    {
        
    }*/
}


