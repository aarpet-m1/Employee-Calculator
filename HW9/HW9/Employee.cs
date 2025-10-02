using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW9
{
    class Employee
    {
        int Number;
        string FirstName, LastName;
        decimal TotalSales;
        public Employee()
        {
            Number = 0;
            FirstName = "n/a";
            LastName = "n/a";
            TotalSales = 10000; //Using default sales
        }
        public Employee(int num_in, string fir_in, string las_in, decimal sale_in)
        //Using first 3 characters as input names
        {
            Number = num_in;
            FirstName = fir_in;
            LastName = las_in;
            TotalSales = sale_in;
        }
        public Employee(int num_in, string fir_in, decimal sale_in)
        {
            Number = num_in;
            FirstName = fir_in;
            TotalSales = sale_in;
        }
        public Employee(int num_in, decimal sale_in)
        {
            Number = num_in;
            TotalSales = sale_in;
        }
        public void CalculatePay(decimal s)
        {
            double sale_in, TakeHomeTemp, TakeHome, FederalTax, RetirementContribution, SocialSecurityTax;
            sale_in = Convert.ToDouble(s);
            TakeHomeTemp = sale_in * 0.09;
            FederalTax = TakeHomeTemp * 0.18;
            RetirementContribution = TakeHomeTemp * 0.10;
            SocialSecurityTax = TakeHomeTemp * 0.06;
            TakeHome = TakeHomeTemp - (FederalTax + RetirementContribution + SocialSecurityTax);
            Console.WriteLine("Take Home (9%): {0:c}\t Federal Tax (18%): {1:c}\t Retirement Contribution (10%): {2:c}\t Social Security Tax (6%): {3:c}", TakeHome, FederalTax, RetirementContribution, SocialSecurityTax);
        }
        public void DisplayInfo()
        {
            Console.WriteLine("Number: {0}\t First Name: {1}\t Last Name: {2}\t Total Sales: {3:c}\t", Number, FirstName, LastName, TotalSales);
        }
        public int number
        {
            get { return Number; }
            set { Number = value; }
        }
        public string firstName
        {
            get { return FirstName; }
            set { FirstName = value; }
        }
        public string lastName
        {
            get { return LastName; }
            set { LastName = value; }
        }
        public decimal totalSales
        {
            get { return TotalSales; }
            set { TotalSales = value; }
        }

        //Destructor:
        ~Employee () { }
    }
}
