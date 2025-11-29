using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp
{
    public class SalesAgent : Employee
    {
        
        private const decimal _comission = 0.0005m;
        
        public decimal TotalSales { get; set; }
        
        public decimal CalculateComission()
        {
            return TotalSales * _comission;
        }
        protected override decimal CalculateGrossPay()
        {
            return CalculateBasicSalary() + CalculateOverTime() + CalculateComission();
        }

        public override void ShowSalarySlip()
        {
            Console.WriteLine($"Employee : {Id} ({FullName})");
            Console.WriteLine($"Hours Logged : {LoggedHours} hrs");
            Console.WriteLine($"Hourly Rate : {HourlyRate}/hr");
            Console.WriteLine($"Basic Salary : {CalculateBasicSalary().ToString("C")}");
            Console.WriteLine($"Over Time : {CalculateOverTime().ToString("C")}");
            Console.WriteLine($"Total Sales : {TotalSales.ToString("C")}");
            Console.WriteLine($"Comission : {CalculateComission().ToString("C")}");
            Console.WriteLine($"Gross Pay : {CalculateGrossPay().ToString("C")}");
            Console.WriteLine($"Tax Amount : {CalculateTaxAmount().ToString("C")}");
            Console.WriteLine($"Net Salary : {CalculateNetSalary().ToString("C")}");
        }
    }
}
