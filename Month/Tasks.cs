using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Month
{
    internal class Tasks
    {
        List<Month> dataList = new List<Month>();

        public void readMonthNumber()
        {
            bool noneError = true;
            byte number = 0;
            try
            {
                do
                {
                    Console.WriteLine("Please give the number of the month!");
                    string input = Console.ReadLine();
                    number = Convert.ToByte(input);
                    if (number > 0 && number < 13)
                    {
                        noneError = false;
                    }
                    else
                    {
                        throw new Exception("Invalid number of month!");
                    }
                } while (noneError);
                Month month = new Month(number);
                dataList.Add(month);
            }
            catch (Exception e) { 
                Console.WriteLine("Error: "+e.ToString());
            }
            
        }
        public void writeMonthDays() {

            string text = "";
            foreach (var item in dataList)
            {
                if (item.monthDays.ToString().Length > 2) {
                    text = item.monthDays.ToString().Substring(0,2)+" or "+item.monthDays.ToString().Substring(2,2);
                }
                else
                {
                    text = item.monthDays.ToString();
                }
                Console.WriteLine("Days of month: " + text+" day");
            }
        }
    }
}
