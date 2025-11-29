namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee[] employees =
            {
                new Manager
                {
                    Id = 1001,
                    FName = "Omar",
                    LName = "Mohamed",
                    HourlyRate = 10,
                    ExpectedHours = 40,
                    LoggedHours = 40,
                    Allowance = 100
                },
                new SalesAgent
                {
                    Id = 1002,
                    FName = "Reem",
                    LName = "Ahmed",
                    HourlyRate = 10,
                    ExpectedHours = 40,
                    LoggedHours = 45,
                    TotalSales = 10000
                },
                new HandyMan
                {
                    Id = 1003,
                    FName = "Salah",
                    LName = "Adel",
                    HourlyRate = 5,
                    ExpectedHours = 40,
                    LoggedHours = 65,
                    Hardship = 75
                },
                new SoftwareEngineer
                {
                    Id = 1004,
                    FName = "Lara",
                    LName = "Abdallah",
                    HourlyRate = 10,
                    ExpectedHours = 40,
                    LoggedHours = 40,
                    TrainingAllowance = 50,
                    StoryPointCompleted=8
                }

            };
            foreach (var employee in employees)
            {
                Console.WriteLine($"--------- {employee.GetType().Name} ---------");
                employee.ShowSalarySlip();
                Console.WriteLine();
            }

        }
    }
}
