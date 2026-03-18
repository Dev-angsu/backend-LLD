using System.Collections.Generic;

namespace DesignPatternsAPI.Patterns.Structural.Composite
{
    // <summary>
    // Composite Pattern: Compose objects into tree structures to represent part-whole hierarchies.
    // Composite lets clients treat individual objects and compositions of objects uniformly.
    // 
    // Use Case: A company organization chart where an Employee (Leaf) has a salary, 
    // and a Department/Manager (Composite) has a salary which is the sum of all its subordinates.
    // When you call GetSalary() on the CEO, it recursively calculates the entire company's payroll.
    //
    // When to Use Composite:
    // 1. Tree structures: When you have hierarchical data (File System, HTML DOM, Organization Chart).
    // 2. Uniformity: When you want clients to ignore the difference between compositions of objects and individual objects.
    // </summary>

    // 1. Component Interface
    public interface IOrganizationComponent
    {
        string GetName();
        decimal GetSalary();
        string DisplayStructure(int depth = 0);
    }

    // 2. Leaf (Has no children)
    public class Employee : IOrganizationComponent
    {
        private readonly string _name;
        private readonly decimal _salary;

        public Employee(string name, decimal salary)
        {
            _name = name;
            _salary = salary;
        }

        public string GetName() => _name;
        public decimal GetSalary() => _salary;
        
        public string DisplayStructure(int depth = 0)
        {
            return new string('-', depth * 2) + $" [{_name} (Salary: ${_salary})]\n";
        }
    }

    // 3. Composite (Contains children)
    public class Manager : IOrganizationComponent
    {
        private readonly string _name;
        private readonly decimal _baseSalary;
        private readonly List<IOrganizationComponent> _subordinates = new List<IOrganizationComponent>();

        public Manager(string name, decimal baseSalary)
        {
            _name = name;
            _baseSalary = baseSalary;
        }

        public void AddSubordinate(IOrganizationComponent component)
        {
            _subordinates.Add(component);
        }

        public string GetName() => _name;

        public decimal GetSalary()
        {
            decimal totalSubordinateSalary = 0;
            foreach (var subordinate in _subordinates)
            {
                totalSubordinateSalary += subordinate.GetSalary();
            }
            return _baseSalary + totalSubordinateSalary;
        }

        public string DisplayStructure(int depth = 0)
        {
            string structure = new string('-', depth * 2) + $" + {_name} (Mgr Base: ${_baseSalary}, Dept Total: ${GetSalary()})\n";
            foreach (var sub in _subordinates)
            {
                structure += sub.DisplayStructure(depth + 1);
            }
            return structure;
        }
    }
}
