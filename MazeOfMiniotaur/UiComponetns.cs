using MazeOfMiniotaur.Models;
using static System.Net.Mime.MediaTypeNames;

namespace MazeOfMiniotaur;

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

    //INSTRUCTIONS
    public const string Instructions = @"Controls explore:
- Use arrow keys to move

Control Combat:
- Use any key to advance

Map symbols:
- # Wall
- . Floor
- @ Player
- M Monster
- C Chest
- T Stairs
- ? Unexplored
";
    

    public const string MainMenuOptionsScreen =
        @"Select an option: 

 1. Start Game
 2. Credits
 3. Exit";

    public const string DefaultName = "Theseus";
    public const string StartNewGameScreen = @"Press ENTER to play as Theseus
or choose your own hero's name: ";

    public const string CreditsScreen = @"Credits: The Maze of the Minotaur © Bampbomp 2026
Asccii Art is AI generated

Press any key to continue...";

    public const string ExitGameScreen = @"Exiting the game...";

    public const string GameOverScreen = @"You have died! The Minotaur will continue to plague the Labyrinth. Game Over.";
    public const string GameCompleted = @"The Minotaur has been defeated, the kingdom can now live in peace!";


    //ENEMY ASCII ART

    public const string EnemyRatAsciiArt = @"  ()---()
  ( . . )
   \___/
  /| O |\
 / |___| \
(_/     \_)";

    public const string EnemyBatAsciiArt = @" /\                 /\
/ \'._   (\_/)   _.'/ \
|.''._'--(o.o)--'_.''.|
 \_ / `;=/ "" \=;` \ _/
   `\__| \___/ |__/`
        \(_|_)/
        ";

    public const string EnemyViperAsciiArt = @"         /^\/^\
       _|__|  O|
\/     /~   \_/ \
 \____|_________/\
       \_______   \
               `\  \
                 |  |
                /  /
               /  /
              /  /
             /  /
            /__/
    ";

    public const string EnemyHarpyAsciiArt = @"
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

    public const string EnemyWolfAsciiArt = @"
      / \__
 (    @\___
 /         O
/   (_____/
/_____/   U
";

    public const string EnemyHydraAsciiArt = @"
 (o.o)   (o.o)   (o.o)
  ) (     ) (     ) (
 /   \   /   \   /   \
(     \_/     \_/     )
 \                   /
  \_________________/
     |  |     |  |
     (___)   (___) ";

    public const string EnemyCerberosAsciiArt = @"
   /\_/\   /\_/\   /\_/\
  ( o.o ) ( o.o ) ( o.o )
   > ^ <   > ^ <   > ^ <
   /   \___/   \___/   \
  /                     \
 /  /                 \  \
(___)\_______________/(___)";
    public const string EnemyMedusaAsciiArt = @"
  (S) (S)
 (S) (S) (S)
(S) (o.o) (S)
 \___|___/
   / | \
  /  |  \
 (   |   )
  \__|_/";
    public const string EnemyMinotaurAsciiArt = @"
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

    //INTRO STRINGS
    public static readonly string[] IntroStrings =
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

    public const string PressEnterToContinue = "Press Enter to continue...";

    //CHEST STRINGS

    public static string OpenWeaponChest(Player player, Weapon item) { return $@" 
{item.Data.AsciiArt}

You found a chest!
Inside was a {player.Weapon.Data.Name}"; }

    public static string OpenXpChest(int xp) { return $@"
You found a chest!
Inside was {xp} XP"; }

    //COMBAT STRINGS

    public static string PlayerUi(Player player)
    {
        return $@"
Name: {player.Name}
Level: {player.Level}

HP: {player.CurrentHp}/{player.MaxHp}
Attack: {player.Attack}
Defense: {player.Defense}
Weapon: {player.Weapon.Data.Name}
XP: {player.Xp}/{player.XpToNextLevel}";
    }

    public static string EnemyUi(EnemyInstance enemy)
    {
        return $@"
Name: {enemy.Name}
HP: {enemy.CurrentHp}/{enemy.MaxHp}";
    }

    public static string LevelUp(Player player) => $"Level Up => {player.Level}";
    public static string EnemyEncountered(EnemyInstance enemy) => $"You encountered an {enemy.Name}!";
    public static string AttackEnemy(EnemyInstance enemy, int damage) => $"You attacked the {enemy.Name} for {Math.Max(damage - enemy.Defense, 0)} damage!";
    public static string EnemyDefeated(EnemyInstance enemy) => $"You defeated the {enemy.Name}! You gained {enemy.Xp} XP!";
    public static string AttackPlayer(Player player, EnemyInstance enemy, int damage) => $"The {enemy.Name} attacked you for {Math.Max(damage - player.Defense, 0)} damage!";
    public static string PlayerDied(EnemyInstance enemy) => $"You were defeated by the {enemy.Name}!";
}
