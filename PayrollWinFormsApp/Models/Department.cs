namespace PayrollWinFormsApp.Models;

public class Department
{
    public int DepartmentId { get; set; }
    public string Country { get; set; } = string.Empty;

    public Country? CountryRef { get; set; }
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
