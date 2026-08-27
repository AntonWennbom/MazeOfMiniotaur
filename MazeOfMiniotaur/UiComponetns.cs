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

        public const string StartNewGameScreen = @"Enter your hero's name: ";

        public const string CreditsScreen = @"Credits: The Maze of the Minotaur © Bampbomp 2026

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
  /  \______   ______/  \
 /   _      \ /      _   \
/___/ \      Y      / \___\
       \__ _/|\_ __/
          \  U  /
           \___/
        ";

        public static string EnemyViperAscciArt = @"
              ____
             / . .\
             \  ---<
              \  /
    __________/ /
 _ /_ _________/
// /_//
 \___/
    ";

        public static string EnemyHarpyAscciArt = @"
 ,     ,
(\____/)
 (_oo_)
   (O)
 __||__ ";

        public static string EnemyWolfAscciArt = @"
                   / \__
                  /  ___/
                 /  /
      /\/\/\____/  /
     /              \
    /  /____/  /\____\
   /  /     /  /
  /  /     /  /
 /  /     /  /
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
    }
}
