namespace Personalregister;

public sealed class EmployeeRegistry

{

    private readonly List<Employee> _employees = [];

    private int _nextId = 1;

    public int Count => _employees.Count;

    public Employee AddEmployee(string name, decimal salary)

    {

        Employee employee = new(_nextId, name, salary);

        _nextId++;

        _employees.Add(employee);

        return employee;

    }

    public IReadOnlyList<Employee> GetAll()

    {

        return _employees.AsReadOnly();

    }

    public decimal GetTotalSalary()

    {

        return _employees.Sum(e => e.Salary);

    }

}
