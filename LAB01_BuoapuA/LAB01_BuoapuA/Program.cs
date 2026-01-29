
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
            int shapeNum = 0;
            int numOfBill = 0;
            int numofPenny = 0;
            double amountToConvert;
            double amountDecimals;
            string response = "";

            do
            {
                canvas.Clear();
                Console.Clear();

                string heading = "Lab01 - Buoapu, A";
                int consoleWidth = Console.WindowWidth;
                int leftPadding = (consoleWidth - heading.Length) / 2;
                Console.WriteLine(new string(' ', leftPadding) + heading);


                Console.Write("How much do you want to convert ?");
                double.TryParse(Console.ReadLine().Trim(), out amountToConvert);
                amountDecimals = Math.Round((amountToConvert - (int)amountToConvert), 2);


                numOfFifty = (int)(amountToConvert / 50);
                amountToConvert -= numOfFifty * 50;
                if (numOfFifty > 0)
                {
                    shapeNum++;
                    numOfBill++;
                }
                numOfTwenty = (int)(amountToConvert / 20);
                amountToConvert -= numOfTwenty * 20;
                if (numOfTwenty > 0)
                {
                    shapeNum++;
                    numOfBill++;
                }
                numOfTen = (int)(amountToConvert / 10);
                amountToConvert -= numOfTen * 10;
                if (numOfTen > 0)
                {
                    shapeNum++;
                }
                numOfFive = (int)(amountToConvert / 5);
                amountToConvert -= numOfFive * 5;
                if (numOfFive > 0)
                {
                    shapeNum++;
                    numOfBill++;
                }
                numOfTwo = (int)(amountToConvert / 2);
                amountToConvert -= numOfTwo * 2;
                if (numOfTwo > 0)
                {
                    shapeNum++;
                    numOfBill++;
                }
                numOfOne = (int)(amountToConvert / 1);
                amountToConvert -= numOfOne * 1;
                if (numOfOne > 0)
                {
                    shapeNum++;
                    numOfBill++;
                }
                numofQuarter = (int)(amountDecimals / 0.25);
                amountDecimals -= numofQuarter * 0.25;
                if (numofQuarter > 0)
                {
                    shapeNum++;
                    numofPenny++;
                }
                amountDecimals = Math.Round(amountDecimals, 2);
                numofCent = (int)(amountDecimals / 0.10);
                if (numofCent > 0)
                {
                    shapeNum++;
                    numofPenny++;
                }
                amountDecimals -= numofCent * 0.10;
                amountDecimals = Math.Round(amountDecimals, 2);
                numofFiveCent = (int)(amountDecimals / 0.05);
                if (numofFiveCent > 0)
                {
                    shapeNum++;
                    numofPenny++;
                }
                amountDecimals -= numofFiveCent * 0.05;
                amountDecimals = Math.Round(amountDecimals, 2);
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

                do {
                    Console.Write("Do you want to inout another number(Y/N)");
                    response = Console.ReadLine().ToLower().Trim();
                    bool isValid = response == "y" || response == "n";

                    if (!isValid)
                    {
                        Console.WriteLine("Input a valid answer");
                    }
                } while (response != "y" && response != "n");
                
            } while (response == "y");
        }
        static void DisplayCurrency(CDrawer canvas, int numOfFifty, int numOfTwenty, int numOfTen, int numOfFive, int numOfTwo,int  numOfOne,
                        int numofQuarter, int numofCent, int numofFiveCent)
        {
            // Each item: label, count, isBill
            var items = new List<(string label, int count, bool isBill)>
                        {
                        ("$50", numOfFifty, true),
                        ("$20", numOfTwenty, true),
                        ("$10", numOfTen, true),
                        ("$5",  numOfFive,  true),
                        ("$2",  numOfTwo,  true),
                        ("$1",  numOfOne,  true),
                        ("25c", numofQuarter, false),
                        ("10c", numofCent, false),
                        ("5c",  numofFiveCent,  false)
                        };
        
                // Grid settings
                int margin = 20;
                int cellW = 180;
                int cellH = 120;

                int cols = Math.Max(1, (canvas.ScaledWidth - margin * 2) / cellW);

                int index = 0;

                foreach (var it in items)
                {
                    if (it.count <= 0) continue;

                    int col = index % cols;
                    int row = index / cols;

                    int x0 = margin + col * cellW;
                    int y0 = margin + row * cellH;

                    // draw the denomination label + count
                    canvas.AddText($"{it.label}  x{it.count}", 14, x0, y0, cellW, 20, Color.White);

                    if (it.isBill)
                    {
                        // Bill rectangle
                        int rx = x0 + 20;
                        int ry = y0 + 35;
                        int rw = 140;
                        int rh = 70;

                        canvas.AddRectangle(rx, ry, rw, rh, Color.DarkGreen, 2, Color.LightGreen);
                    }
                    else
                    {
                        // Coin circle
                        int cx = x0 + 90;
                        int cy = y0 + 70;
                        int radius = 35;

                        canvas.AddEllipse(cx - radius, cy - radius, radius * 2, radius * 2,
                                          Color.Goldenrod, 2, Color.Khaki);
                    }

                    index++;
                }
            }
        }
        }
    
