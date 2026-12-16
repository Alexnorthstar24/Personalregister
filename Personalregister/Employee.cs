using System.Globalization;

namespace Personalregister;

public sealed class Employee

{

    public int Id { get; }

    public string Name { get; private set; }

    public decimal Salary { get; private set; }

    public Employee(int id, string name, decimal salary)

    {

        if (id <= 0)

        {

            throw new ArgumentOutOfRangeException(nameof(id), "ID måste vara större än 0.");

        }

        Id = id;

        Name = ValidateAndNormalizeName(name);

        Salary = ValidateSalary(salary);

    }

    public void UpdateSalary(decimal newSalary)

    {

        Salary = ValidateSalary(newSalary);

    }

    private static string ValidateAndNormalizeName(string? name)

    {

        if (string.IsNullOrWhiteSpace(name))

        {

            throw new ArgumentException("Namn får inte vara tomt.", nameof(name));

        }

        return name.Trim();

    }

    private static decimal ValidateSalary(decimal salary)

    {

        if (salary < 0m)

        {

            throw new ArgumentOutOfRangeException(nameof(salary), "Lön kan inte vara negativ.");

        }

        return decimal.Round(salary, 2, MidpointRounding.AwayFromZero);

    }

    public override string ToString()

    {

        CultureInfo svCulture = CultureInfo.GetCultureInfo("sv-SE");

        return $"[{Id}] {Name} - {Salary.ToString("C", svCulture)}";

    }

}
