namespace PayrollWinFormsApp.Models;

public class Department
{
    public int DepartmentId { get; set; }
    public int CountryId { get; set; }

    public Country? Country { get; set; }
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public string DisplayName => Country?.CountryName ?? $"CountryId: {CountryId}";
}
