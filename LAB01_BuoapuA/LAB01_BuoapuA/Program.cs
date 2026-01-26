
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
            //declare variables


            Console.Write("");
        }
    }
}
