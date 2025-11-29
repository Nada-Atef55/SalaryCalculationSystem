
namespace ConsoleApp
{
    public abstract class Employee
    {
        protected const decimal _overTime = 1.5m;
        protected const decimal _taxAmount = 0.1m;
        public int Id { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public decimal HourlyRate { get; set; }
        public int ExpectedHours { get; set; }
        public int LoggedHours { get; set; }
        public string FullName => FName + " " + LName;
        public decimal CalculateBasicSalary()
        {
            return ExpectedHours * HourlyRate;
        }

        protected decimal CalculateOverTime()
        {
            int OverTime = Math.Max(LoggedHours - ExpectedHours, 0);
            return OverTime * _overTime * HourlyRate;
        }
        protected abstract decimal CalculateGrossPay();

        protected decimal CalculateTaxAmount()
        {
            return CalculateGrossPay() * _taxAmount;
        }

        protected decimal CalculateNetSalary()
        {
            return CalculateGrossPay() - CalculateTaxAmount();
        }
        public abstract void ShowSalarySlip();
        
    }
}
