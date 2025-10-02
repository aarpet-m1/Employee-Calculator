using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW9
{
    class Program
    {
        static void Main(string[] args)
        {
            TestEmployee construct = new TestEmployee();
            construct.ConstructorTest();
            TestEmployee user = new TestEmployee();
            user.UserInputTest();

            Console.Write("Press any key to exit program.");
            Console.ReadLine();
        }
    }
}
