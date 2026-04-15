namespace PayrollWinFormsApp.Models;

public class Country
{
    public int CountryId { get; set; }
    public string CountryName { get; set; } = string.Empty;

    public ICollection<Department> Departments { get; set; } = new List<Department>();
}
