namespace PayrollWinFormsApp.DTOs;

public sealed class PayslipViewRow
{
    public int PayslipId { get; set; }
    public string Month { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public int TotalHours { get; set; }
    public int SalaryRate { get; set; }
    public byte PremiumPercentage { get; set; }
}
