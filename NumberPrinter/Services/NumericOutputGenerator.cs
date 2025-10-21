using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace NumberPrinter.Services
{
    public class NumericOutputGenerator
    {
        string _name;
        //just for a testing example
        int upperLimit = 3000;
        int lowerLimit = -3000;

        public NumericOutputGenerator(string name)
        {
            _name = name;
        }

        public string GenerateOutputForNumber(int i)
        {

            if (i < lowerLimit || i > upperLimit)
            {
                throw new ArgumentException($"Parameter must be between {lowerLimit} and {upperLimit}");
            }

            //Overriding Condition.  Print Name and continue
            if (i % 7 == 0 && i % 5 == 0 && i % 3 == 0)
            {
                return _name;
            }

            string output = "";

            // This means something
            if (i % 3 == 0)
            {
                output += "fizz";
            }

            if (i % 5 == 0)
            {
                output += "buzz";
            }

            if (i % 7 == 0)
            {
                output += "pop";
            }

            if ("".Equals(output))
            {
                output += i.ToString();
            }

            return output;
        }
    }
}
