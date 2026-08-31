using MazeOfMiniotaur.Models;

namespace MazeOfMiniotaur
{
    public static class UiComponetns
    {

        public const string TitleScreenAscii = @"
     _____ _  _ ____    __  __   _ _____ _____    ___ ____    _____ _  _ ____
    |_   _| || | __|   |  \/  | /_\  _ / | __/   / _ \| _|   |_   _| || | __|
      | | | __ | _|    | |\/| |/ _ \/ /  | _|   | (_) | _|     | | | __ | _| 
      |_| |_||_|___|   |_|  |_/_/ \_\___||___|   \___/|_|      |_| |_||_|___|

                   __  __ ___ _  _  ___ _____ _   _   _ ___        
                  |  \/  |_ _| \| |/ _ \_   _/_\ | | | | _ \      
                  | |\/| || || .` | (_) || |/ _ \| |_| |   /      
                  |_|  |_|___|_|\_|\___/ |_/_/ \_\\___/|_|_\      
    ";

        public const string MainMenuOptionsScreen =
            @"Select an option: 
 1. Start Game
 2. Credits
 3. Exit";

        public const string DefaultName = "Theseus";
        public const string StartNewGameScreen = @"Enter your hero's name: ";

        public const string CreditsScreen = @"Credits: The Maze of the Minotaur © Bampbomp 2026
Asccii Art is AI generated

Press any key to continue...";

        public const string ExitGameScreen = @"Exiting the game...";

        public const string GameOverScreen = @"You have died! The Minotaur will continue to plague the Labyrinth. Game Over.";
        public const string GameCompleted = @"The Minotaur has been defeated, the kingdom can now live in peace!";
        public static string PlayerUi(Player player)
        {
            return $@"
Name: {player.Name}
Level: {player.Level}
XP: {player.Xp}
HP: {player.CurrentHp}/{player.MaxHp}
Attack: {player.Attack}
Defense: {player.Defense}
Weapon: {player.Weapon.Data.Name}";
        }

        public static string EnemyUi(EnemyInstance enemy)
        {
            return $@"
Name: {enemy.Name}
HP: {enemy.CurrentHp}/{enemy.MaxHp}";
        }

        public static string EnemyRatAscciArt = @"
  ()---()
  ( . . )
   \___/
  /| O |\
 / |___| \
(_/     \_)";

        public static string EnemyBatAscciArt = @"            
 /\                 /\
/ \'._   (\_/)   _.'/ \
|.''._'--(o.o)--'_.''.|
 \_ / `;=/ "" \=;` \ _/
   `\__| \___/ |__/`
        \(_|_)/
        ";

        public static string EnemyViperAscciArt = @"
      /^\/^\
    _|__|  O|
\/     /~   \_/ \
 \____|__________/\
       \_______   \
               `\  \
                 |  |
                /  /
               /  /
              /  /
             /  /
            /__/
    ";

        public static string EnemyHarpyAscciArt = @"
            .-.
           (o.o)
            |=|
          __|=|__
       .-`  | |  `-.
      /  /\ | | /\  \
     /  /__\| |/__\  \
    /__/____| |____\__\
       /  /| | |\  \
      /__/ | | | \__\
           /_/ \_\
          /_/   \_\
         /_/     \_\ ";

        public static string EnemyWolfAscciArt = @"
      / \__
 (    @\___
 /         O
/   (_____/
/_____/   U
";

        public static string EnemyHydraAscciArt = @"
 (o.o)   (o.o)   (o.o)
  ) (     ) (     ) (
 /   \   /   \   /   \
(     \_/     \_/     )
 \                   /
  \_________________/
     |  |     |  |
     (___)   (___) ";

        public static string EnemyCerberosAscciArt = @"
   /\_/\   /\_/\   /\_/\
  ( o.o ) ( o.o ) ( o.o )
   > ^ <   > ^ <   > ^ <
   /   \___/   \___/   \
  /                     \
 /  /                 \  \
(___)\_______________/(___)";
        public static string EnemyMedusaAscciArt = @"
  (S) (S)
 (S) (S) (S)
(S) (o.o) (S)
 \___|___/
   / | \
  /  |  \
 (   |   )
  \__|_/";
        public static string EnemyMinotaurAscciArt = @"
      ,     ,
     (\____/)
      (_oo_)
        (O)
      __||__ 
     (      )
    (        )
   (          )
  (            )
 (              )
(                )";
        public static string[] introStrings =
            {
                "Now you stand at the entrance of the Minotaur's maze.",
                "",
                "You smell a pungent stench drifting up from the stone halls below.",
                "Every breath tastes of rust, dust, and old blood.",
                "",
                "Somewhere in the dark, heavy hooves drag across the floor.",
                "The maze is awake. It knows you are here.",
                "",
                "Step forward, if you dare.",
                "There is no turning back."
            };

        public static string PressEnterToContinue = "Press Enter to continue...";

        public static string OpenWeaponChest(Player player, Weapon item) { return $@" 
{item.Data.AsciiArt}

You found a chest!
Inside was a {player.Weapon.Data.Name}"; }

        public static string OpenXpChest(int xp) { return $@"
You found a chest!
Inside was {xp} XP"; }

        //public const string EnemyEncountered() = "You have encountered an enemy!";
    }
}
