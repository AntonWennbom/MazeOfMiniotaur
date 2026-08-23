using System;
using System.Collections.Generic;
using System.Text;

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
 2. Load Game
 3. Credits
 4. Exit";

        public const string StartNewGameScreen = @"Enter your hero's name: ";

        public const string CreditsScreen = @"Credits: (C) Bampbomp 2026

 Press any key to continue...";

        public const string ExitGameScreen = @"Exiting the game...";
    }
}
