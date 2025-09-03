///////////////////////////////////////////////////////////////////////////////////////////////////////////////
///                                                                                                          //
/// Author         : Blaise Corcoran                                                                         //
/// Major          : Computer Science                                                                        //
/// Creation Date  : February 6th, 2023                                                                      //
/// Due Date       : March 5th, 2023                                                                         //
/// Course         : CSC 240                                                                                 //
/// Professor Name : Professor Pham                                                                          //
/// Assignment     : #2                                                                                      //
/// Filename       : Program.cs                                                                              //
/// Purpose        : The purpose of this program is to act as a text-based adventure RPG game completely     //
///                  controllable via the command line.                                                      //
///                                                                                                          //
///////////////////////////////////////////////////////////////////////////////////////////////////////////////
using System;

namespace Project_2
{
    class TheGreatEscapeFromKmart
    {
        //the game variables
        //user input
        public static string userInputYN;
        public static string userInputDirection;
        //Player Stats
        public static int MaxPlayerDmg;
        public static int MaxPlayerHlth;
        public static int MinPlayerHlth;
        //Player Inventory
        public static string[] PlayerInventory;
        public static int inventoryCount;
        //Boss and Enemy stats
        public static int enemyDmg;
        public static int enemyHlth;
        public static string enemyName;

        //resets the game's data
        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : resetGameData                                               //
        /// Description   : This function resets the game's data                        //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void resetGameData()
        {
            MaxPlayerDmg = 20;
            MaxPlayerHlth = 40;
            MinPlayerHlth = 0;
            PlayerInventory = new string[4];
            inventoryCount = 0;
        }

        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : Main                                                        //
        /// Description   : This function runs the main routine of the program          //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        //main routine
        public static void Main()
        {
            resetGameData();
            titleScreen();
            janitorsCloset();
            theBack1stTime();
        }

        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : titleScreen                                                 //
        /// Description   : This function displays the game's title screen              //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        //title screen
        static void titleScreen()
        {
            //Title
            Console.Clear();
            Console.WriteLine("-----------------------------------------------------------------------------------------------------------\n");
            Console.WriteLine("-                             The Great Escape From K-Mart!!                                              -\n");
            Console.WriteLine("-                                 by [REDACTED]                                                           -\n");
            Console.WriteLine("-                                       CSC240                                                            -\n");
            Console.WriteLine("-                                     March 2023                                                          -\n");
            Console.WriteLine("-                                     Project 2                                                           -\n");
            Console.WriteLine("-----------------------------------------------------------------------------------------------------------\n");
            Console.WriteLine("\n");

            //About
            Console.WriteLine("------------------------------------------------------------------------------------------------------------------------------------------\n");
            Console.WriteLine("-About This Game:                                                                                                                        -\n");
            Console.WriteLine("-It’s 1993 and you find that you need to go to K-Mart to pick up groceries.                                                              -\n");
            Console.WriteLine("-On your way there, a homeless man insists upon giving you a single celery stick. With no other options left,                            -\n");
            Console.WriteLine("-you eat the celery stick and find that it tastes funny. You disregard this event and move on with your day.                             -\n");
            Console.WriteLine("-As you shop there, you find that your eyes are starting to get a little heavy. You know this isn’t the best place to fall asleep in,    -\n");
            Console.WriteLine("-but who cares? It’s 1993 and you live in America, you can do whatever you want. (As long as its not illegal.) So you fall asleep.       -\n");
            Console.WriteLine("-[Throughout the Game, there will be a series of commands that you may input. They include directions such as:]                          -\n");
            Console.WriteLine("-1.) [When Continuing]       North, South, East, and West (N / S / E / W)                                                                 -\n");
            Console.WriteLine("-2.) [When Given a Decision] Yes or No (Y / N)                                                                                           -\n");
            Console.WriteLine("-3.) [In Battle]             Attack, and Heal (A, H)                                                                                     -\n");
            Console.WriteLine("------------------------------------------------------------------------------------------------------------------------------------------\n");
            Console.WriteLine("\n");

            //Rating
            Console.WriteLine("------------------------------------------------------------------------------------------------------------\n");
            Console.WriteLine("-A Fair Warning:                                                                                           -\n");
            Console.WriteLine("-This game is rated T for Teen and may contain content not suitable for those under 13.                    -\n");
            Console.WriteLine("------------------------------------------------------------------------------------------------------------\n");
            Console.WriteLine("\n");

            Console.WriteLine("DO YOU WISH TO START? (Y/N)");
            userInputYN = Console.ReadLine();
            switch (userInputYN)
            {
                case "Y":
                    janitorsCloset();
                    break;
                case "N":
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Command Not Recognized! Try Again");
                    break;
            }
        }

        //the janitor's closet
        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : janitorsCloset                                              //
        /// Description   : This function acts as the janitor's closet room.            //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void janitorsCloset()
        {
            Console.Clear();
            Console.WriteLine("You wake up. The last thing you can remember is shopping for groceries at K-Mart.\n");
            Console.WriteLine("you find that you are in a Janitor’s closet of some sort. \n");
            Console.WriteLine("You also find that you are still wearing the same clothes you last remember being in,\n");
            Console.WriteLine("and they’re still dope as hell! You find that there’s a pile of bones right next to you.\n");
            Console.WriteLine("The clothes look remarkably similar to that homeless man you saw a little while ago.\n");
            Console.WriteLine("You don’t know why but you feel like the homeless man’s intentions with making you consume that celery stick were sinister.\n");
            Console.WriteLine("With nothing left to do, you decide to leave the Janitor’s closet, and go forth.\n");
        }
        //the back, the 1st time you enter
        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : theBack1stTime                                              //
        /// Description   : This function acts as the room accounting for the player's  //
        ///                 first time entering the back room.                          //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void theBack1stTime()
        {
            Console.Clear();
            Console.WriteLine("You leave the janitor’s closet and are met with the horror that is the back room of a K-Mart building.\n");
            Console.WriteLine("It looks old, worn-out, and it smells like athlete’s foot.\n");
            Console.WriteLine("The ceiling is falling apart, and some tiles are straight up missing.\n");
            Console.WriteLine("Worst of all, you find a calendar on the wall. The calendar reads, February 2023.\n");
            Console.WriteLine("You have been sleeping for over 30 years. You find yourself overwhelmed with fear and anguish.\n");
            Console.WriteLine("You decide that it is your goal to leave in one-piece and alert everyone you once knew, to your sudden re-appearance.\n");
            Console.WriteLine("However, this inner-monologue is cut short when a disgruntled employee comes across you.\n");
            Console.WriteLine("His appearance is not very intimidating. He’s roughly 5’1 and wears glasses.\n");
            Console.WriteLine("His skinniness is one indicative of genetics rather than a proper diet and exercise.\n");
            Console.WriteLine("He has mild acne, and could probably get rid of it if he tried. He also has greasy brown hair, and a neck beard.\n");
            Console.WriteLine("So yeah, not much to write home about.\n");
            Console.WriteLine("He yells at you with harsh language but you ignore it, and continue to look around.\n");
            Console.WriteLine("Out of rage, the employee slaps you. You decide that this needs to be dealt with, and you fight him.\n");
            Console.WriteLine("You are about to fight the first boss, do you wish to continue? (Y/N)\n");
            userInputYN = Console.ReadLine();
            if (userInputYN == "Y")
            {
                //Fight
                DisgruntledEmployee();
            }
            if (userInputYN == "N")
                theBack1stTime();
            
        }

        //fight against the Disgruntled Employee
        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : DisgruntledEmployee                                         //
        /// Description   : This function acts as the fight against the first boss.     //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void DisgruntledEmployee()
        {
            Console.Clear();
            enemyHlth = 30;
            enemyDmg = 10;
            enemyName = "Disgruntled Employee";
            if (battleSystem(enemyHlth, enemyDmg, enemyName) == true)
                winBoss1();
            else
                loseBoss1();
        }

        //win
        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : winBoss1                                                    //
        /// Description   : This function acts as the win prompt for defeating boss 1.  //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void winBoss1()
        {
            Console.Clear();
            Random random = new Random();
            int statRoll = random.Next(10, 30);
            MaxPlayerDmg = MaxPlayerDmg + statRoll;
            MaxPlayerHlth = MaxPlayerHlth + 20;
            Console.WriteLine("You have successfully defeated the disgruntled employee!\n");
            Console.WriteLine("You gain +20 max health, and have " + MaxPlayerHlth + " health in total!\n");
            Console.WriteLine("You roll for an upgrade on your damage stats.\n");
            Console.WriteLine("You gain +" + statRoll + " max damage!\n");
            Console.WriteLine("You have " + MaxPlayerDmg + " total damage!\n");
            Console.WriteLine("You also find that the formerly alive disgruntled employee has pepper spray on him.\n");
            Console.WriteLine("Do you wish to add this item to your inventory? (Y/N)\n");
            //prompt for if the player wants to add the pepper spray to their inventory
            userInputYN = Console.ReadLine();
            if (userInputYN == "Y" || userInputYN == "y")
            {
                PlayerInventory[0] = "Pepper Spray";
                inventoryCount++;
                MaxPlayerDmg = MaxPlayerDmg + 10;
                Console.WriteLine(PlayerInventory[0] + " has been equipped to inventory slot 1\n");
                Console.WriteLine("You also gained +10 Max damage, and have " + MaxPlayerDmg + " max damage in total\n");
                Console.WriteLine("You now have " + inventoryCount + " item(s) in your inventory\n");
            }
            if (userInputYN == "N" || userInputYN == "n")
                Console.WriteLine("You might regret this later on.\n");
            //prompt for what the player wants to do next
            Console.WriteLine("Do you wish to move North, East, or West, (N/E/W)");
            userInputDirection = Console.ReadLine();
            switch (userInputDirection)
            {
                case "N":
                    trashCompactRoom1stTime();
                    break;
                case "E":
                    electronicsStockRoom();
                    break;
                case "W":
                    emergencyExit();
                    break;
            }
        }

        //lose
        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : loseBopss1                                                  //
        /// Description   : This function acts as the lose prompt for getting killed by //
        ///                 boss 1.                                                     //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void loseBoss1()
        {
            Console.WriteLine("The disgruntled employee puts one final blow to your face. You have lost the fight, and are now unconscious forever….\n");
            Console.WriteLine("Do you wish to restart the game? (Y/N)");
            userInputYN = Console.ReadLine();
            if (userInputYN == "Y" || userInputYN == "y")
                Main();
            if (userInputYN == "N" || userInputYN == "n")
                Environment.Exit(0);
        }

        //the back after you defeat the disgruntled employee
        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : theBack2ndTime                                              //
        /// Description   : This function acts as the back room after the player has    //
        ///                 defeated the first boss.                                    //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void theBack2ndTime()
        {
            Console.Clear();
            Console.WriteLine("You return to the Back room. Nothing has changed.\n");
            Console.WriteLine("Do you wish to move North, East, or West? (N/E/W)");
            userInputDirection = Console.ReadLine();
            switch (userInputDirection)
            {
                case "N":
                    trashCompactRoom1stTime();
                    break;
                case "E":
                    electronicsStockRoom();
                    break;
                case "W":
                    emergencyExit();
                    break;
            }
        }

        //the battle system
        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : battleSystem                                                //
        /// Description   : This function acts as the logic behind the battle system    //
        /// Parameters    : int enemyHlth, int enemyDmg, string enemyName               //
        /// Return Value  : true, if boss is defeated                                   //
        ///                 false, if player is killed                                  //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static bool battleSystem(int enemyHlth, int enemyDmg, string enemyName)
        {
            //necessary variables
            Random random = new Random();
            string PlayerCMD;
            int PlayerHlth = MaxPlayerHlth;
            
            Console.WriteLine("BEGIN THE FIGHT!!!\n\n");

            while (enemyHlth >= 0)
            {
                //enemy's turn to deal damage
                enemyDmg = random.Next(1, enemyDmg);
                PlayerHlth = PlayerHlth - enemyDmg;
                Console.WriteLine(enemyName + " attacks and does " + enemyDmg + " damage\n");
                Console.WriteLine("You now have " + PlayerHlth + " Health\n");

                //check if the player's health is depleted before the turn is passed over
                if (PlayerHlth < 0)
                    return false;

                //Your Turn to Deal Damage
                Console.WriteLine("What do you want to do? Attack, Heal? (A/H)");
                PlayerCMD = Console.ReadLine();
                switch (PlayerCMD)
                {
                    //attack
                    case "A":
                        //damage is randomized from 0 to the player's current max damage
                        int PlayerDmg = random.Next(1, MaxPlayerDmg);
                        //Attack message
                        Console.WriteLine("You attack " + enemyName + " and deal " + PlayerDmg + " damage!!\n");
                        //subtract the enemy health
                        enemyHlth = enemyHlth - PlayerDmg;
                        Console.WriteLine(enemyName + " now has " + enemyHlth + " health.\n");
                        break;
                    //heal
                    case "H":
                        //heals randomly on a scale from 0 to 5
                        int heal = random.Next(0, 5);
                        PlayerHlth = PlayerHlth + heal;
                        Console.WriteLine("You healed +" + heal + " health, and now have " + PlayerHlth + " health\n");
                        break;
                }
                if (enemyHlth < 0)
                    return true;
            }
            //default flag
            return false;
        }

        //emergency exit room
        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : emergencyExit                                               //
        /// Description   : This function acts as the emergency exit room               //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void emergencyExit()
        {
            Console.Clear();
            Console.WriteLine("You approach what you believe to be an emergency exit.\n");
            Console.WriteLine("However, as you approach it, you see another employee beside the door.\n");
            Console.WriteLine("“It’s Locked, don’t even bother.” Says the employee. You ask if the employee is 100% sure.\n");
            Console.WriteLine("The employee seems to get rather sad and tears enter their eyes.\n");
            Console.WriteLine("“I’ve been trapped here for the past week. I just wanna go home!!!”\n");
            Console.WriteLine("Feeling the awkwardness of this situation, you decide to leave.\n");
            Console.WriteLine("Do you wish to move North, or East? (N/E)");
            userInputDirection = Console.ReadLine();
            switch (userInputDirection)
            {
                case "N":
                    bedStockRoom();
                    break;
                case "E":
                    theBack2ndTime();
                    break;
            }
        }

        //electronics stock room
        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : electronicsStockRoom                                        //
        /// Description   : This function acts as the electronics stock room.           //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void electronicsStockRoom()
        {
            Console.Clear();
            Console.WriteLine("You find yourself approaching a room containing various unopened electronic devices.\n");
            Console.WriteLine("There are treadmills that look rather unused. There are various cell phones from different eras.\n");
            Console.WriteLine("But your eyes are drawn towards one specific type of item.\n");
            Console.WriteLine("The item type in question is the various unopened televisions.\n");
            Console.WriteLine("You’ve always been lead to believe that stealing is wrong, but you figure it wouldn’t be THAT bad.\n");
            Console.WriteLine("Do you steal one of the TV's?");
            userInputYN = Console.ReadLine();
            if (userInputYN == "Y")
            {
                //Theres probably a better way to do this
                //if the inventory is empty
                if (inventoryCount == 0)
                {
                    PlayerInventory[0] = "TV";
                    inventoryCount++;
                    Console.WriteLine(PlayerInventory[0] + " has been added to inventory slot 1\n");
                    Console.WriteLine("Congratulations!! You are now a criminal! How does it feel to have that on your conscience?\n");
                }
                //if the inventory has 1 item
                else if (inventoryCount == 1)
                {
                    PlayerInventory[1] = "TV";
                    inventoryCount++;
                    Console.WriteLine(PlayerInventory[1] + " has been added to inventory slot 2\n");
                    Console.WriteLine("Congratulations!! You are now a criminal! How does it feel to have that on your conscience?\n");
                }
                //if the inventory has 2 items in it
                else if (inventoryCount == 2)
                {
                    PlayerInventory[2] = "TV";
                    inventoryCount++;
                    Console.WriteLine(PlayerInventory[2] + " has been added to inventory slot 3\n");
                    Console.WriteLine("Congratulations!! You are now a criminal! How does it feel to have that on your conscience?\n");
                }
                //if the inventory has 3 items in it
                else if (inventoryCount == 3)
                {
                    PlayerInventory[3] = "TV";
                    inventoryCount++;
                    Console.WriteLine(PlayerInventory[3] + " has been added to inventory slot 4\n");
                    Console.WriteLine("Congratulations!! You are now a criminal! How does it feel to have that on your conscience?\n");
                }
                //if inventory is full
                else if (inventoryCount == 4)
                    Console.WriteLine("Cannot add item, your inventory is too full!!!\n");
            }
            if (userInputYN == "N")
                Console.WriteLine("Congratulations! You did the morally correct thing, and you are NOT a criminal!\n");

            Console.WriteLine("Do you wish to move North or West (N/W)");
            userInputDirection = Console.ReadLine();
            switch (userInputDirection)
            {
                case "N":
                    snackFoodStockRoom();
                    break;
                case "W":
                    theBack2ndTime();
                    break;
            }
        }

        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : trashCompactRoom1stTime                                     //
        /// Description   : This function acts as the first time the player enters the  //
        ///                 trash compactor room.                                       //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void trashCompactRoom1stTime()
        {
            Console.Clear();
            Console.WriteLine("You continue on and find that you are now in what appears to be the trash compactor room.\n");
            Console.WriteLine("It doesn’t smell as bad as you thought it would, seeing as there are various bags of trash laying around with flies looming over them.\n");
            Console.WriteLine("In fact, the back actually smells worse now that you think of it.\n");
            Console.WriteLine("As you occupy yourself with these thoughts, you fail to realize that the bags of trash are now moving together and are taking the form of a 6 foot tall monster.\n");
            Console.WriteLine("The trash monster makes a noise that goes, “GRAAGAGGAGAHHHH!!!”\n");
            Console.WriteLine("Which finally catches your attention, as you get ready to fight the monster.\n");
            Console.WriteLine("You are about to fight the 2nd boss, do you want to move on? (Y/N)\n");
            userInputYN = Console.ReadLine();
            if (userInputYN == "Y")
            {
                TrashMonster();
            }
            if (userInputYN == "N")
                trashCompactRoom1stTime();
        }

        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : trashCompactRoom2ndTime                                     //
        /// Description   : This function acts as the trash compactor room after the    //
        ///                 defeated the 2nd boss.                                      //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void trashCompactRoom2ndTime()
        {
            Console.Clear();
            Console.WriteLine("Its the trash compactor room, what of it?\n");
            Console.WriteLine("Do you wish to move North, South, East, or West?");
            userInputDirection = Console.ReadLine();
            switch (userInputDirection)
            {
                case "N":
                    pharmacy1stTime();
                    break;
                case "S":
                    theBack2ndTime();
                    break;
                case "E":
                    snackFoodStockRoom();
                    break;
                case "W":
                    bedStockRoom();
                    break;
            }
        }

        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : TrashMonster                                                //
        /// Description   : This function acts as the fight for the 2nd boss.           //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void TrashMonster()
        {
            Console.Clear();
            enemyHlth = 40;
            enemyDmg = 20;
            enemyName = "Trash Monster";
            if (battleSystem(enemyHlth, enemyDmg, enemyName) == true)
                winBoss2();
            else
                loseBoss2();
        }

        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : winBoss2                                                    //
        /// Description   : This function acts as the win prompt for defeating boss 2.  //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void winBoss2()
        {
            Random random = new Random();
            int statRoll = random.Next(10, 30);
            MaxPlayerDmg = MaxPlayerDmg + statRoll;
            MaxPlayerHlth = MaxPlayerHlth + 20;
            Console.Clear();
            Console.WriteLine("You have successfully defeated the trash monster!\n");
            Console.WriteLine("You gain +20 max health, and have " + MaxPlayerHlth + " health in total!\n");
            Console.WriteLine("You roll for an upgrade on your damage stats.\n");
            Console.WriteLine("You gain +" + statRoll + " max damage!\n");
            Console.WriteLine("You have " + MaxPlayerDmg + " total damage!\n");
            Console.WriteLine("Do you wish to move North, South, East, or West?");
            userInputDirection = Console.ReadLine();
            switch (userInputDirection)
            {
                case "N":
                    pharmacy1stTime();
                    break;
                case "S":
                    theBack2ndTime();
                    break;
                case "E":
                    snackFoodStockRoom();
                    break;
                case "W":
                    bedStockRoom();
                    break;
            }
        }

        //////////////////////////////////////////////////////////////////////////////////////
        ///                                                                                 //
        /// Function Name : loseBoss2                                                       //
        /// Description   : This function acts as the lose prompt for losing the 2nd boss.  //
        /// Parameters    : None                                                            //
        /// Return Value  : None                                                            //
        ///                                                                                 //
        ///                                                                                 //
        //////////////////////////////////////////////////////////////////////////////////////
        static void loseBoss2()
        {
            Console.Clear();
            Console.WriteLine("The trash monster see’s you in your vulnerable state, and sees an opportunity.\n");
            Console.WriteLine("The monster picks you up and eats you. It thinks you taste like the Doritos Locos Tacos from Taco Bell.\n");
            Console.WriteLine("You have lost the fight, and will be digested in the monster’s stomach soon.\n");
            Console.WriteLine("Do you wish to restart the game? (Y/N)\n");
            userInputYN = Console.ReadLine();
            if (userInputYN == "Y")
                Main();
            if (userInputYN == "N")
                Environment.Exit(0);
        }

        //snack food stock room
        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : snackFoodsStockRoom                                         //
        /// Description   : This function acts as the snack foods stock room.           //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void snackFoodStockRoom()
        {
            Console.Clear();
            Console.WriteLine("You approach a room filled with various snack foods. They’re all mostly expired though.\n");
            Console.WriteLine("You fail to notice an 80-year-old man wearing nothing but paper bags for clothing.\n");
            Console.WriteLine("He is eating a 15-year-old bag of Cheez-It’s. He notices your frankly disgusted expression.\n");
            Console.WriteLine("He barks, “What are you looking at?” You decide that maybe its time to leave this room and never ever come back here.\n");
            Console.WriteLine("Do you want to go West, North, or South? (W/N/S)");
            userInputDirection = Console.ReadLine();
            switch (userInputDirection)
            {
                case "N":
                    layAway();
                    break;
                case "S":
                    electronicsStockRoom();
                    break;
                case "W":
                    trashCompactRoom2ndTime();
                    break;
            }
        }

        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : bedStockRoom                                                //
        /// Description   : This function acts as the bed stock room.                   //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void bedStockRoom()
        {
            Console.Clear();
            Console.WriteLine("You enter a stock room that seems as though it houses the various unsold stock of beds.\n");
            Console.WriteLine("You also begin to feel a little sleepy and think you might want to take a rest.\n");
            Console.WriteLine("Do you want to take a little rest? (Y/N)");
            userInputYN = Console.ReadLine();
            if (userInputYN == "Y")
            {
                MaxPlayerHlth = MaxPlayerHlth + 20;
                Console.WriteLine("You feel refreshed. You gain +20 max health.\n");
                Console.WriteLine("You now have " + MaxPlayerHlth + " health");
            }
            if (userInputYN == "N")
                Console.WriteLine("Ok. Suit yourself. You could have gotten a refreshing nap, but you just HAD to be stubborn.\n");

            Console.WriteLine("Do you want to go East, North, or South? (E/N/S)");
            userInputDirection = Console.ReadLine();
            switch (userInputDirection)
            {
                case "E":
                    trashCompactRoom2ndTime();
                    break;
                case "N":
                    frozenFoods();
                    break;
                case "S":
                    emergencyExit();
                    break;
            }
        }

        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : pharmacy1stTime                                             //
        /// Description   : This function acts as the 1st time the player enters the    //
        ///                 pharmacy department.                                        //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void pharmacy1stTime()
        {
            Console.Clear();
            Console.WriteLine("You now approach the surprisingly clean and up-kept, Pharmacy.\n");
            Console.WriteLine("Further more, you see someone at the counter. They appear to be running that department, and you move on with your life.\n");
            Console.WriteLine("As you pass by, she says, “HALT!” You stop in your tracks and pay full attention to her words.\n");
            Console.WriteLine("“It seems you forgot to pick up your PRESCRIPTION!!”\n");
            Console.WriteLine("She’s then joined by dozens of levitating flu shot needles, medicine tablets, and other such medicinal objects.\n");
            Console.WriteLine("It’s now that you realize, you have yet another foe to conquer before you can leave this place.\n");
            Console.WriteLine("You are about to move onto the 3rd boss? Is this ok? (Y/N)");
            userInputYN = Console.ReadLine();
            if(userInputYN == "Y")
                evilPharmacist();
            if (userInputYN == "N")
                pharmacy1stTime();
        }

        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : evilPharmacist                                              //
        /// Description   : This function acts as the fight against the 3rd boss.       //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void evilPharmacist()
        {
            Console.Clear();
            enemyHlth = 60;
            enemyDmg = 40;
            enemyName = "Crazed Pharmacist";
            if (battleSystem(enemyHlth, enemyDmg, enemyName) == true)
                winBoss3();
            else
                loseBoss3();
        }

        ///////////////////////////////////////////////////////////////////////////////////
        ///                                                                              //
        /// Function Name : winBoss3                                                     //
        /// Description   : This function acts as the win prompt for the 3rd boss fight. //
        /// Parameters    : None                                                         //
        /// Return Value  : None                                                         //
        ///                                                                              //
        ///                                                                              //
        ///////////////////////////////////////////////////////////////////////////////////
        static void winBoss3()
        {
            Random random = new Random();
            int statRoll = random.Next(10, 30);
            MaxPlayerDmg = MaxPlayerDmg + statRoll;
            MaxPlayerHlth = MaxPlayerHlth + 20;
            Console.Clear();
            Console.WriteLine("You have successfully defeated the crazed pharmacist!\n");
            Console.WriteLine("You gain +20 max health, and have " + MaxPlayerHlth + " health in total!\n");
            Console.WriteLine("You roll for an upgrade on your damage stats.\n");
            Console.WriteLine("You gain +" + statRoll + " max damage!\n");
            Console.WriteLine("You have " + MaxPlayerDmg + " total damage!\n");
            Console.WriteLine("Do you wish to move North, South, East, or West?");
            userInputDirection = Console.ReadLine();
            switch (userInputDirection)
            {
                case "N":
                    salesFloor();
                    break;
                case "S":
                    trashCompactRoom2ndTime();
                    break;
                case "E":
                    layAway();
                    break;
                case "W":
                    frozenFoods();
                    break;
            }

        }

        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : loseBoss3                                                   //
        /// Description   : This function acts as the the lose prompt for boss 3.       //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void loseBoss3()
        {
            Console.WriteLine("The crazed pharmacist takes your life force via their injection needles and you are dead.\n");
            Console.WriteLine("You have lost the fight, as well as your life.\n");
            userInputYN = Console.ReadLine();
            if (userInputYN == "Y")
                Main();
            if (userInputYN == "N")
                Environment.Exit(0);
        }

        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : pharmacy2ndTime                                             //
        /// Description   : This function acts as the pharmacy dept. after the player   //
        ///                 defeats boss 3.                                             //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void pharmacy2ndTime()
        {
            Console.Clear();
            Console.WriteLine("You’re back in the pharmacy department. Everything is just as you left it.\n");
            Console.WriteLine("Do you want to go North, South, East, or West? (N/S/E/W) \n");
            userInputDirection = Console.ReadLine();
            switch (userInputDirection)
            {
                case "N":
                    salesFloor();
                    break;
                case "S":
                    trashCompactRoom2ndTime();
                    break;
                case "E":
                    layAway();
                    break;
                case "W":
                    frozenFoods();
                    break;
            }
        }

        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : frozenFoods                                                 //
        /// Description   : This function acts as the frozen foods dept.                //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void frozenFoods()
        {
            Console.Clear();
            Console.WriteLine("You are currently in the frozen foods department.\n");
            Console.WriteLine("The food here looks like it hasn't been touched or re-stocked for a while.\n");
            Console.WriteLine("In fact, there are a bunch of ice cream tubs that have freezer burns on the lids. Feeling disgust, you look away.\n");
            Console.WriteLine("Do you wish to move North, South, or East? (N/S/E)");
            userInputDirection = Console.ReadLine();
            switch (userInputDirection)
            {
                case "N":
                    salesFloor();
                    break;
                case "S":
                    bedStockRoom();
                    break;
                case "E":
                    pharmacy2ndTime();
                    break;
            }
        }

        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : lawAway                                                     //
        /// Description   : This function acts as the lay away dept.                    //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void layAway()
        {
            Console.Clear();
            Console.WriteLine("You see the Lay Away Department and decide to approach it.\n");
            Console.WriteLine("There is nobody here and nothing going on. In fact, it’s so empty that you see a tumbleweed pass by.\n");
            Console.WriteLine("I really don’t know why your curiosity lead you to such an uninteresting and not-so-noteworthy place.\n");
            Console.WriteLine("Do you want to go North, South, or West? (N/S/W)\n");
            userInputDirection = Console.ReadLine();
            switch (userInputDirection)
            {
                case "N":
                    salesFloor();
                    break;
                case "S":
                    snackFoodStockRoom();
                    break;
                case "W":
                    pharmacy2ndTime();
                    break;
            }
        }

        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : salesFloor                                                  //
        /// Description   : This function acts as the sales floor.                      // 
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void salesFloor()
        {
            Console.Clear();
            Console.WriteLine("You enter the sales floor and see the exit. Filled with glee, you decide to bolt for the entrance.\n");
            Console.WriteLine("As you bolt for the entrance, you hear a familiar sound, “Attention, K-Mart Shoppers!”\n");
            Console.WriteLine("A cloud of blue mist blocks your sight and your ability to move. Just then, a familiar figure shows his ugly head.\n");
            Console.WriteLine("It’s the K-Mart mascot himself, Mr. Bluelight. “Good job young one! You have shown immaculate bravery in your quest to get out of here.\n"); 
            Console.WriteLine("But you forgot one thing,” the mascot bellows.\n");
            Console.WriteLine("“You forgot that you are destined to be here forever!”\n");
            Console.WriteLine("“The homeless man who gave you the drugged celery was ME! The one who shoved you in the closet was ME! I did all of this!”\n");
            Console.WriteLine("You inquire why he did this.\n");
            Console.WriteLine("He shows you his anger as he explains, “K-Mart is a dead brand in today’s world!“\n");
            Console.WriteLine("“We need a consumer like you to tell us why we worked when we were at out peak 30 years ago!“\n");
            Console.WriteLine("”But now that you want to leave, I suppose I have no choice but to kill you and steal your eternal soul, but enough talk! HAVE AT YOU!”\n");
            Console.WriteLine("Just one more fight, you tell yourself, just one more fight and you can leave this nightmare.\n");
            Console.WriteLine("You are about to move onto the final boss? Is this ok? (Y/N)");
            userInputYN = Console.ReadLine();
            if (userInputYN == "Y")
                mrBluelight();
            if (userInputYN == "N")
                salesFloor();
        }

        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : mrBluelight                                                 //
        /// Description   : This function acts as the final boss fight.                 //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void mrBluelight()
        {
            Console.Clear();
            enemyHlth = 100;
            enemyDmg = 60;
            enemyName = "Mr. Bluelight";
            if (battleSystem(enemyHlth, enemyDmg, enemyName) == true)
                winFinal();
            else
                loseFinal();
        }

        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : winFinal                                                    //
        /// Description   : This function acts as the win prompt for the final boss.    //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void winFinal()
        {
            Console.Clear();
            Console.WriteLine("You have successfully defeated Mr. Bluelight. You can now exit the K-Mart after being trapped there for over 30 years.\n");
            Console.WriteLine("Yet, when you exit the building you hear a loud voice that you cannot make out. It lingers on and on until it becomes clearer and clearer.\n");
            Console.WriteLine("“Come on, Wake Up!” You wake up. And notice that you are still at K-Mart, in the exact position you last remember being conscious in before the events that just transpired occurred.\n");
            Console.WriteLine("You ask the employee what year it is. The employee responds, “It’s 1993. Are you on drugs or something?”\n");
            Console.WriteLine("Overwhelmed with joy, you hug the employee to their blatant dismay.\n");
            Console.WriteLine("They mumble, “I do not get paid enough!” However, you fail to care and are just happy to be back in the year of our lord, 1993.\n");
            Console.WriteLine("Do you want to re-play the game? (Y/N)");
            userInputYN = Console.ReadLine();
            if (userInputYN == "Y")
                Main();
            if (userInputYN == "N")
                Environment.Exit(0);
        }

        //////////////////////////////////////////////////////////////////////////////////
        ///                                                                             //
        /// Function Name : loseFinal                                                   //
        /// Description   : this function acts as the lose prompt for the final boss.   //
        /// Parameters    : None                                                        //
        /// Return Value  : None                                                        //
        ///                                                                             //
        ///                                                                             //
        //////////////////////////////////////////////////////////////////////////////////
        static void loseFinal()
        {
            Console.Clear();
            Console.WriteLine("Mr. Bluelight straight up just killed you.\n");
            Console.WriteLine("You’re dead. You no longer exist.\n");
            Console.WriteLine("Furthermore, nobody remembers you.\n");
            Console.WriteLine("You are forgotten. Lost to the sands of time. Dust.\n");
            Console.WriteLine("The only thing I, the narrator, can do left is play god. Unfortunately, it means going back to the very beginning.\n");
            Console.WriteLine("Would you like to restart this journey from scratch? (Y/N)\n");
            userInputYN = Console.ReadLine();
            if (userInputYN == "Y")
                Main();
            if (userInputYN == "y")
                Main();
            if (userInputYN == "N")
                Environment.Exit(0);
            if(userInputYN == "n")
                Environment.Exit(0);
        }
    }
}
