using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lab_Assignment_5
{
    public enum EmployeeType { Salary, Hourly, Commission }

    public class Employee
    {
        public EmployeeType Type { get; set; }
        public string EmployeeID { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string SSN { get; set; } = "";


        public double SalaryPerYear { get; set; } = 0;


        public double HourlyRate { get; set; } = 0;
        public double OvertimeRate { get; set; } = 0;

        public double CommissionRate { get; set; } = 0;
        public List<double> Sales { get; set; } = new List<double>();

        public Employee() { }


        public void AddSale(double amount)
        {
            if (Sales == null)
                Sales = new List<double>();

            Sales.Add(amount);
        }


        public double CalculateWeeklyPay()
        {
            switch (Type)
            {
                case EmployeeType.Salary:
                    return SalaryPerYear / 52.0;

                case EmployeeType.Hourly:
                    double basePay = HourlyRate * 40;
                    double overtimePay = OvertimeRate * 10; 
                    return basePay + overtimePay;

                case EmployeeType.Commission:
                    double totalSales = Sales?.Sum() ?? 0;
                    return totalSales * CommissionRate;

                default:
                    return 0;
            }
        }


        public static List<Employee> LoadAllFromFile(string path)
        {
            var list = new List<Employee>();
            if (!File.Exists(path)) return list;

            var lines = File.ReadAllLines(path);
            Employee current = null;

            foreach (var raw in lines)
            {
                var line = raw.Trim();
                if (string.IsNullOrEmpty(line)) continue;

                if (line.StartsWith("[Employee]"))
                {
                    if (current != null) list.Add(current);
                    current = new Employee();
                    continue;
                }

                if (current == null) continue;

                var parts = line.Split(new[] { ':' }, 2);
                if (parts.Length < 2) continue;
                var key = parts[0].Trim();
                var val = parts[1].Trim();

                switch (key)
                {
                    case "Type":
                        Enum.TryParse<EmployeeType>(val, true, out var t);
                        current.Type = t;
                        break;

                    case "EmployeeID": current.EmployeeID = val; break;
                    case "FirstName": current.FirstName = val; break;
                    case "LastName": current.LastName = val; break;
                    case "SSN": current.SSN = val; break;
                    case "SalaryPerYear": double.TryParse(val, out var spy); current.SalaryPerYear = spy; break;
                    case "HourlyRate": double.TryParse(val, out var hr); current.HourlyRate = hr; break;
                    case "OvertimeRate": double.TryParse(val, out var ot); current.OvertimeRate = ot; break;
                    case "CommissionRate": double.TryParse(val, out var cr); current.CommissionRate = cr; break;

                    case "Sales":
                        current.Sales = val.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                            .Select(s => { double.TryParse(s.Trim(), out var d); return d; }).ToList();
                        break;
                }
            }

            if (current != null) list.Add(current);
            return list;
        }


        public static void SaveAllToFile(string path, List<Employee> employees)
        {
            var lines = new List<string>();
            foreach (var emp in employees)
            {
                lines.Add("[Employee]");
                lines.Add($"Type: {emp.Type}");
                lines.Add($"EmployeeID: {emp.EmployeeID}");
                lines.Add($"FirstName: {emp.FirstName}");
                lines.Add($"LastName: {emp.LastName}");
                lines.Add($"SSN: {emp.SSN}");

                if (emp.Type == EmployeeType.Salary)
                {
                    lines.Add($"SalaryPerYear: {emp.SalaryPerYear}");
                }
                else if (emp.Type == EmployeeType.Hourly)
                {
                    lines.Add($"HourlyRate: {emp.HourlyRate}");
                    lines.Add($"OvertimeRate: {emp.OvertimeRate}");
                }
                else if (emp.Type == EmployeeType.Commission)
                {
                    lines.Add($"CommissionRate: {emp.CommissionRate}");
                    if (emp.Sales != null && emp.Sales.Count > 0)
                        lines.Add($"Sales: {string.Join(',', emp.Sales)}");
                }

                lines.Add(string.Empty);
            }

            File.WriteAllLines(path, lines);
        }
    }
}
