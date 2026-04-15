using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PayrollWinFormsApp.Models;

public class Payslip
{
    [Key]
    public int PayslipId { get; set; }

    [Column(TypeName = "date")]
    public DateTime Month { get; set; }

    public int EmployeeId { get; set; }

    public int TotalHours { get; set; }

    public int SalaryRate { get; set; }

    public byte PremiumPercentage { get; set; }

    public Employee? Employee { get; set; }
}
