
namespace ConsoleApp
{
    public class HandyMan : Employee
    {
        public decimal Hardship {  get; set; }
        protected override decimal CalculateGrossPay()
        {
            return CalculateBasicSalary() + CalculateOverTime() + Hardship;
        }

        public override void ShowSalarySlip()
        {
            Console.WriteLine($"Employee : {Id} ({FullName})");
            Console.WriteLine($"Hours Logged : {LoggedHours} hrs");
            Console.WriteLine($"Hourly Rate : {HourlyRate}/hr");
            Console.WriteLine($"Basic Salary : {CalculateBasicSalary().ToString("C")}");
            Console.WriteLine($"Over Time : {CalculateOverTime().ToString("C")}");
            Console.WriteLine($"Hardship : {Hardship.ToString("C")}");
            Console.WriteLine($"Gross Pay : {CalculateGrossPay().ToString("C")}");
            Console.WriteLine($"Tax Amount : {CalculateTaxAmount().ToString("C")}");
            Console.WriteLine($"Net Salary : {CalculateNetSalary().ToString("C")}");
        }

    }
}
