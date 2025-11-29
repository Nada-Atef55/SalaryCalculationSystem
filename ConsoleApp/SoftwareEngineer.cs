
namespace ConsoleApp
{
    public class SoftwareEngineer : Employee
    {
        
        private const decimal _bonus = 40m;
        public decimal TrainingAllowance { get; set; }
        public int StoryPointCompleted {  get; set; }
        

        public decimal CalculateBonus()
        {
            return StoryPointCompleted >= 8 ? _bonus : 0;
        }
        protected override decimal CalculateGrossPay()
        {
            return CalculateBasicSalary() + CalculateOverTime() + TrainingAllowance + CalculateBonus();
        }

        public override void ShowSalarySlip()
        {
            Console.WriteLine($"Employee : {Id} ({FullName})");
            Console.WriteLine($"Hours Logged : {LoggedHours} hrs");
            Console.WriteLine($"Hourly Rate : {HourlyRate}/hr");
            Console.WriteLine($"Basic Salary : {CalculateBasicSalary().ToString("C")}");
            Console.WriteLine($"Over Time : {CalculateOverTime().ToString("C")}");
            Console.WriteLine($"Training Allowance : {TrainingAllowance.ToString("C")}");
            Console.WriteLine($"Bonus : {CalculateBonus().ToString("C")}");
            Console.WriteLine($"Gross Pay : {CalculateGrossPay().ToString("C")}");
            Console.WriteLine($"Tax Amount : {CalculateTaxAmount().ToString("C")}");
            Console.WriteLine($"Net Salary : {CalculateNetSalary().ToString("C")}");
        }
    }
}
