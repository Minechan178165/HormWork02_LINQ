using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HormWork02_LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var employees = new List<Employee>
    {
        new FullTimeEmployee("Alice", 350000),
        new PartTimeEmployee("Bob", 2000, 120),
        new FullTimeEmployee("Charlie", 250000),
        new PartTimeEmployee("Diana", 1800, 100)
    };

            // LINQを使用して給与が月額30万円以上の社員をフィルタリング
            Console.WriteLine("===高給社員（３０万円以上）===");
            var highEarners = from emp in employees
                              where emp.Salary >= 300000
                              select emp;
            foreach (var emp in highEarners)
            {
                Console.WriteLine($"氏名: {emp.Name}, 給与: {emp.Salary}円");
            }


            //　給与の高い順から低い順に並べ替え
            Console.WriteLine("===給与の高い順から低い順に並べ替え===");
            var sortedEmployees = from emp in employees
                                  orderby emp.Salary descending
                                  select emp;
            foreach (var emp in sortedEmployees)
            {
                Console.WriteLine($"氏名: {emp.Name}, 給与: {emp.Salary}円");
            }


            //　追加処理　

            // 全社員の給与の合計を計算
            Console.WriteLine("===全社員の給与の合計===");
            var totalSalary = employees.Sum(emp => emp.Salary);
            Console.WriteLine($"全社員の給与の合計: {totalSalary}円");

            // パートタイム社員の平均時給を計算
            Console.WriteLine("===パートタイム社員の平均時給===");

            var partTimeEmployees = employees.OfType<PartTimeEmployee>();
            var averageHourlyRate = partTimeEmployees.Average(emp => emp.HourlyRate);

            Console.WriteLine($"パートタイム社員の平均時給: {averageHourlyRate}円");


            Console.ReadLine();

        }
    }

    abstract class Employee
    {
        // 氏名
        public string Name { get; set; }

        // 給与
        public decimal Salary { get; set; }
        public void DisplayInfo(string name, decimal salary)
        {
            Name = name;
            Salary = salary;
        }
    }

    class FullTimeEmployee : Employee
    {
        // フルタイム社員の特有のプロパティやメソッドを追加できます

        public FullTimeEmployee(string name,decimal salary)
        {
            // コンストラクタの実装
            Name = name;
            Salary = salary;
        }
    }

    class PartTimeEmployee : Employee
    {
        public decimal HourlyRate { get; private set; }
        public int HoursWorked { get; private set; }

        public PartTimeEmployee(string name, decimal hourlyRate, int hoursWorked)
        {
            Name = name;
            HourlyRate = hourlyRate;
            HoursWorked = hoursWorked;
            Salary = hourlyRate * hoursWorked;
        }
    }
}
