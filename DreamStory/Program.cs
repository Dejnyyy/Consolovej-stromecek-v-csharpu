using System;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.Title = "🎄 Snowy Christmas Night 🎄";
        Console.CursorVisible = false;
        Random rand = new Random();

        int width = 120;
        int height = 25;
        int snowCount = 120;

        // Generate initial snow positions
        int[] snowX = new int[snowCount];
        int[] snowY = new int[snowCount];
        for (int i = 0; i < snowCount; i++)
        {
            snowX[i] = rand.Next(width);
            snowY[i] = rand.Next(height);
        }

        while (true)
        {
            Console.Clear();

            // --- Snow ---
            for (int i = 0; i < snowCount; i++)
            {
                Console.SetCursorPosition(snowX[i], snowY[i]);
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("*");

                snowY[i]++;
                if (snowY[i] >= height)
                {
                    snowY[i] = 0;
                    snowX[i] = rand.Next(width);
                }
            }

            // --- Big cozy house ---
            Console.ForegroundColor = ConsoleColor.Yellow;
            int houseX = 5, houseY = height - 13;
            string[] house = {
                "          /\\        ",
                "         /  \\       ",
                "        /____\\      ",
                "       /      \\     ",
                "      /________\\    ",
                "     / | .--. | \\   ",
                "    /__|_|__|_|__\\  ",
                "    |  _    _   |   ",
                "    | | |  | |  |   ",
                "    | | |__| |  |   ",
                "    | |______|  |   ",
                "    |    __     |   ",
                "    |___|__|____|   "
            };

            for (int i = 0; i < house.Length; i++)
            {
                Console.SetCursorPosition(houseX, houseY + i);
                Console.Write(house[i]);
            }

            // --- Christmas tree ---
            Console.ForegroundColor = ConsoleColor.Green;
            int treeX = width - 25, treeY = height - 12;
            string[] tree = {
                "     *     ",
                "    ***    ",
                "   *****   ",
                "  *******  ",
                " ********* ",
                "***********",
                "    |||    ",
                "    |||    "
            };

            for (int i = 0; i < tree.Length; i++)
            {
                Console.SetCursorPosition(treeX, treeY + i);
                if (i < tree.Length - 2)
                {
                    foreach (char c in tree[i])
                    {
                        if (c == '*')
                        {
                            Console.ForegroundColor = (ConsoleColor)rand.Next(1, 15);
                            Console.Write("*");
                        }
                        else
                        {
                            Console.Write(c);
                        }
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.Write(tree[i]);
                }
            }

            // --- Text ---
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.SetCursorPosition(width / 2 - 10, height - 2);
            Console.Write("✨ Merry Christmas! ✨");

            Thread.Sleep(150);
        }
    }
}
