using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW9
{
    class TestEmployee
    {
        public void ConstructorTest()
        {
            Employee emp00 = new Employee();
            emp00.DisplayInfo();
            emp00.CalculatePay(emp00.totalSales);
            Employee emp01 = new Employee(01, "John", "Egbert", 41300);
            emp01.DisplayInfo();
            emp01.CalculatePay(emp01.totalSales);
            Employee emp02 = new Employee(02, "Rose", 42000);
            emp02.DisplayInfo();
            emp02.CalculatePay(emp02.totalSales);
            Employee emp03 = new Employee(03, 61200);
            emp03.DisplayInfo();
            emp03.CalculatePay(emp03.totalSales);
        }
        public void UserInputTest()
        {
            Console.WriteLine("Please input for an employee:");
            int number_in;
            string firstName_in, lastName_in;
            decimal totalSales_in;
            bool validNum, validSale;
            do 
            {
                Console.Write("Employee Number: ");
                validNum = int.TryParse(Console.ReadLine(), out number_in);
                if (!validNum)
                    Console.WriteLine("Invalid Input. Please enter an integer.");
                else if (number_in < 0)
                {
                    Console.WriteLine("Invalid Input. ID Number cannot be negative.");
                    validNum = false;
                }
            } while (!validNum);
            Console.Write("First Name: ");
            firstName_in = Console.ReadLine().ToString();
            Console.Write("Last Name: ");
            lastName_in = Console.ReadLine().ToString();
            do
            {
                Console.Write("Total Sales: ");
                validSale = decimal.TryParse(Console.ReadLine(), out totalSales_in);
                if (!validSale)
                    Console.WriteLine("Invalid Input. Please enter an integer.");
                else if (totalSales_in < 0)
                {
                    Console.WriteLine("Invalid Input. Sales amount cannot be negative.");
                    validSale = false;
                }
            } while (!validSale);
            Employee empUSER = new Employee(number_in, firstName_in, lastName_in, totalSales_in);
            Console.WriteLine();
            empUSER.DisplayInfo();
            empUSER.CalculatePay(empUSER.totalSales);
        }
    }
}
