//Lab01 - Buoapu, A
//CMPE1666 - Intermediate Programming


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using GDIDrawer;
using System.Runtime.Remoting.Messaging;
namespace LAB01_BuoapuA
{
    internal class Program
    {
        static void Main(string[] args)
        {

            CDrawer canvas = new CDrawer(800, 600);
            //declare variables
            int numOfFifty;
            int numOfTwenty;
            int numOfTen;
            int numOfFive;
            int numOfTwo;
            int numOfOne;
            int numofQuarter;
            int numofCent;
            int numofFiveCent;
            double amountToConvert;
            double amountDecimals;
            string response = "";
            bool isValid;

            do
            {
                canvas.Clear();
                Console.Clear();

                string heading = "Lab01 - Buoapu, A";
                int consoleWidth = Console.WindowWidth;
                int leftPadding = (consoleWidth - heading.Length) / 2;
                Console.WriteLine(new string(' ', leftPadding) + heading);

                do
                {
                    Console.Write("How much do you want to convert ?");

                    isValid = double.TryParse(Console.ReadLine().Trim().Replace("$", string.Empty), out amountToConvert) && amountToConvert > 0;

                    amountDecimals = Math.Round((amountToConvert - (int)amountToConvert), 2);

                    if (!isValid)
                    {
                        Console.WriteLine("Input a valid positive number");
                    }
                } while (!isValid);

                // Convert to cents (integer) to avoid floating-point errors
                int cents = (int)Math.Round(amountToConvert * 100.0);

                // Round to nearest 5 cents (no pennies in Canada)
                cents = (int)(Math.Round(cents / 5.0) * 5);

                // Bills (in cents)
                numOfFifty = cents / 5000; cents %= 5000;
                numOfTwenty = cents / 2000; cents %= 2000;
                numOfTen = cents / 1000; cents %= 1000;
                numOfFive = cents / 500; cents %= 500;
                numOfTwo = cents / 200; cents %= 200;
                numOfOne = cents / 100; cents %= 100;

                // Coins (in cents)
                numofQuarter = cents / 25; cents %= 25;
                numofCent = cents / 10; cents %= 10;
                numofFiveCent = cents / 5; cents %= 5;

                Console.WriteLine("The conversion is as follows:");
                Console.WriteLine("$50 : " + numOfFifty);
                Console.WriteLine("$20 : " + numOfTwenty);
                Console.WriteLine("$10 : " + numOfTen);
                Console.WriteLine("$5  : " + numOfFive);
                Console.WriteLine("$2  : " + numOfTwo);
                Console.WriteLine("$1  : " + numOfOne);
                Console.WriteLine("25c : " + numofQuarter);
                Console.WriteLine("10c : " + numofCent);
                Console.WriteLine("5c  : " + numofFiveCent);




                DisplayCurrency(canvas, numOfFifty, numOfTwenty, numOfTen, numOfFive, numOfTwo, numOfOne,
                                numofQuarter, numofCent, numofFiveCent);

                do
                {
                    Console.Write("Do you want to inout another number(Y/N)");
                    response = Console.ReadLine().ToLower().Trim();
                    bool check = response == "y" || response == "n";

                    if (!check)
                    {
                        Console.WriteLine("Input a valid answer");
                    }
                } while (response != "y" && response != "n");

            } while (response == "y");
        }
        static void DisplayCurrency(CDrawer canvas, int numOfFifty, int numOfTwenty, int numOfTen, int numOfFive, int numOfTwo, int numOfOne,
                        int numofQuarter, int numofCent, int numofFiveCent)
        {

            var bills = new List<(string label, int count)>
            {
                ("$50", numOfFifty),
                ("$20", numOfTwenty),
                ("$10", numOfTen),
                ("$5",  numOfFive)
                
            };


            var coins = new List<(string label, int count)>
            {
                ("$2",  numOfTwo),
                ("$1",  numOfOne),
                ("25c", numofQuarter),
                ("10c", numofCent),
                ("5c",  numofFiveCent)
            };

            // Grid settings
            int margin = 20;
            int colW = (canvas.ScaledWidth - margin * 3) / 2;   // two columns + gaps
            int leftX = margin;
            int rightX = margin * 2 + colW;


            int y = margin;
            int rowH = 90;

            y += 35;

            // Draw bills stacked in the left column
            int billY = y;
            foreach (var b in bills)
            {
                //if (b.count <= 0) continue;

                canvas.AddText($"{b.label}  x{b.count}", 14, leftX, billY, colW, 20, Color.White);

                int rx = leftX + 20;
                int ry = billY + 25;
                int rw = colW - 40;
                int rh = 45;

                canvas.AddRectangle(rx, ry, rw, rh, Color.DarkGreen, 2, Color.LightGreen);
                billY += rowH;
            }

            // Draw coins stacked in the right column
            int coinY = y;
            foreach (var c in coins)
            {
                //if (c.count <= 0) continue;

                canvas.AddText($"{c.label}  x{c.count}", 14, rightX, coinY, colW, 20, Color.White);

                int cx = rightX + colW / 2;
                int cy = coinY + 50;
                int r = 25;

                canvas.AddEllipse(cx - r, cy - r, r * 2, r * 2, Color.Goldenrod, 2, Color.Khaki);
                coinY += rowH;
            }
        }
    }
}

    
