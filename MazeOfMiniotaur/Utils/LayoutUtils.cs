namespace MazeOfMiniotaur.Utils
{
    public static class LayoutUtils
    {
        public static void WriteCenteredLine(string text, int y, ConsoleColor? color = null)
        {
            if (y < 0 || y >= Console.WindowHeight)
            {
                return;
            }

            int consoleWidth = Math.Max(1, Console.WindowWidth);
            string safeText = text;
            if (safeText.Length > consoleWidth)
            {
                safeText = safeText[..consoleWidth];
            }

            int x = Math.Max(0, (consoleWidth - safeText.Length) / 2);
            var previousColor = Console.ForegroundColor;

            if (color.HasValue)
            {
                Console.ForegroundColor = color.Value;
            }

            ClearConsoleLine(y);
            Console.SetCursorPosition(x, y);
            Console.Write(safeText);

            if (color.HasValue)
            {
                Console.ForegroundColor = previousColor;
            }
        }

        private static void ClearConsoleLine(int y)
        {
            if (y < 0 || y >= Console.WindowHeight)
            {
                return;
            }

            Console.SetCursorPosition(0, y);
            Console.Write(new string(' ', Math.Max(1, Console.WindowWidth)));
        }

        public static int WriteCenteredBlock(string block, int topY)
        {
            var lines = block.Replace("\r", string.Empty).Split('\n');
            int start = 0;
            int end = lines.Length - 1;

            while (start <= end && string.IsNullOrWhiteSpace(lines[start]))
            {
                start++;
            }

            while (end >= start && string.IsNullOrWhiteSpace(lines[end]))
            {
                end--;
            }

            if (start > end)
            {
                return topY;
            }

            int consoleWidth = Math.Max(1, Console.WindowWidth);
            int blockWidth = 0;
            for (int i = start; i <= end; i++)
            {
                if (lines[i].Length > blockWidth)
                {
                    blockWidth = lines[i].Length;
                }
            }

            int blockX = Math.Max(0, (consoleWidth - blockWidth) / 2);

            int outputLineIndex = 0;
            for (int i = start; i <= end; i++)
            {
                int y = topY + outputLineIndex;
                if (y >= 0 && y < Console.WindowHeight)
                {
                    string line = lines[i];
                    if (line.Length > consoleWidth)
                    {
                        line = line[..consoleWidth];
                    }

                    ClearConsoleLine(y);
                    Console.SetCursorPosition(blockX, y);
                    Console.Write(line);
                }

                outputLineIndex++;
            }

            return topY + outputLineIndex;
        }

        public static void PrintCenteredBlock(string block, bool writeLine = true)
        {
            var lines = block.Replace("\r", string.Empty).Split('\n');
            int width = Console.WindowWidth;

            foreach (var line in lines)
            {
                int x = Math.Max(0, (width - line.Length) / 2);
                Console.SetCursorPosition(x, Console.CursorTop);
                if (writeLine)
                {
                    Console.WriteLine(line);
                }
                else
                {
                    Console.Write(line);
                }
            }
        }

    }
}
