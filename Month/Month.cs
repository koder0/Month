using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Month
{
    
    internal class Month
    {
        public Month(byte monthNumber)
        {
            this.monthNumber = monthNumber;
        }

        public byte monthNumber { get; set; }

        public short monthDays
        {
            get
            {
                if (monthNumber == 2)
                {
                    return 2829;
                }
                else if ((monthNumber < 7 && monthNumber % 2 != 0) || (monthNumber == 7))
                {
                    return 31;
                }
                else if ((monthNumber > 8 && monthNumber % 2 == 0) || (monthNumber == 8))
                {
                    return 31;
                }
                else
                {
                    return 30;
                }
            }
        }
    }
}
