using EmployeeApp.Models;
using System.Text.Json;

namespace EmployeeApp.Services
{
    public class EmployeeService
    {
        private readonly string filePath;

        public EmployeeService(IWebHostEnvironment env)
        {
            filePath = Path.Combine(env.ContentRootPath, "App_Data", "employees.json");
        }

        private List<Employee> ReadFromFile()
        {
            if (!File.Exists(filePath))
                return new List<Employee>();

            var jsonData = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<Employee>>(jsonData) ?? new List<Employee>();
        }

        private void WriteToFile(List<Employee> employees)
        {
            var jsonData = JsonSerializer.Serialize(employees, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, jsonData);
        }

        public List<Employee> GetAll()
        {
            return ReadFromFile();
        }

        public Employee? GetById(int id)
        {
            return ReadFromFile().FirstOrDefault(e => e.Id == id);
        }

        public void Add(Employee employee)
        {
            var employees = ReadFromFile();
            employee.Id = employees.Count > 0 ? employees.Max(e => e.Id) + 1 : 1;
            employees.Add(employee);
            WriteToFile(employees);
        }

        public void Update(Employee employee)
        {
            var employees = ReadFromFile();
            var existing = employees.FirstOrDefault(e => e.Id == employee.Id);
            if (existing != null)
            {
                existing.Name = employee.Name;
                existing.Department = employee.Department;
                existing.Salary = employee.Salary;
                WriteToFile(employees);
            }
        }

        public void Delete(int id)
        {
            var employees = ReadFromFile();
            var toRemove = employees.FirstOrDefault(e => e.Id == id);
            if (toRemove != null)
            {
                employees.Remove(toRemove);
                WriteToFile(employees);
            }
        }
    }
}
