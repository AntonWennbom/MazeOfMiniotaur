namespace MazeOfMiniotaur
{
    internal class Intro
    {
        public static void ShowIntro()
        {
            string[] intro = UiComponetns.introStrings;

            int scrollDelay = 600;
            int startOffset = Console.WindowHeight - 1;
            int endOffset = -intro.Length - 2;

            Console.CursorVisible = false;
            Console.ForegroundColor = ConsoleColor.Yellow;

            while (Console.KeyAvailable)
            {
                Console.ReadKey(true);
            }

            for (int offset = startOffset; offset >= endOffset; offset--)
            {
                int width = Console.WindowWidth;
                int height = Console.WindowHeight;

                Console.Clear();

                for (int i = 0; i < intro.Length; i++)
                {
                    int y = offset + i;
                    if (y < 0 || y >= height)
                    {
                        continue;
                    }

                    string line = intro[i];
                    int visibleWidth = Math.Max(10, width - 2);
                    if (line.Length > visibleWidth)
                    {
                        line = line[..visibleWidth];
                    }

                    int x = Math.Max(0, (width - line.Length) / 2);
                    Console.SetCursorPosition(x, y);
                    Console.Write(line);
                }

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.SetCursorPosition(Math.Max(0, width - UiComponetns.PressEnterToContinue.Length - 1), 0);
                Console.Write(UiComponetns.PressEnterToContinue);
                Console.ForegroundColor = ConsoleColor.Yellow;

                bool shouldSkip = false;
                while (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Enter)
                    {
                        shouldSkip = true;
                    }
                }

                if (shouldSkip)
                {
                    break;
                }

                Thread.Sleep(scrollDelay);
            }

            Console.ResetColor();
            Console.CursorVisible = true;
            Console.Clear();
        }
    }
}
