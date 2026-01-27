
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using GDIDrawer;
namespace LAB01_BuoapuA
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string heading = "Lab01 - Buoapu, A";
            int consoleWidth = Console.WindowWidth;
            int leftPadding = (consoleWidth - heading.Length) / 2;
            Console.WriteLine(new string(' ', leftPadding) + heading);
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
            Console.Write("How much do you want to convert ?");
            double.TryParse(Console.ReadLine().Trim(), out amountToConvert);
            amountDecimals = Math.Round((amountToConvert - (int)amountToConvert) , 2);


            numOfFifty = (int)(amountToConvert / 50);
            amountToConvert -= numOfFifty * 50;
            numOfTwenty = (int)(amountToConvert / 20);
            amountToConvert -= numOfTwenty * 20;
            numOfTen = (int)(amountToConvert / 10);
            amountToConvert -= numOfTen * 10;
            numOfFive = (int)(amountToConvert / 5);
            amountToConvert -= numOfFive * 5;
            numOfTwo = (int)(amountToConvert / 2);
            amountToConvert -= numOfTwo * 2;
            numOfOne = (int)(amountToConvert / 1);
            amountToConvert -= numOfOne * 1;
            numofQuarter = (int)(amountDecimals / 0.25);
            amountDecimals -= numofQuarter * 0.25;
            amountDecimals = Math.Round(amountDecimals, 2);
            numofCent = (int)(amountDecimals / 0.10);
            amountDecimals -= numofCent * 0.10;
            amountDecimals = Math.Round(amountDecimals, 2);
            numofFiveCent = (int)(amountDecimals / 0.05);
            amountDecimals   -= numofFiveCent * 0.05;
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


            //UI FOR GDI trying to add a rectangle and text
            int x = canvas.ScaledWidth/4;
           int y = canvas.ScaledHeight / 4;

            canvas.AddCenteredRectangle(x, y, 100, 100, Color.Red);
            canvas.AddText("index", 20,Color.Blue );

            Console.ReadKey();
        }
    }
}
