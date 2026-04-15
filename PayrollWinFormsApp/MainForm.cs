using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using PayrollWinFormsApp.DTOs;
using PayrollWinFormsApp.Models;

namespace PayrollWinFormsApp;

public class MainForm : Form
{
    private readonly PayrollDbContext _dbContext;

    private readonly TabControl _tabControl;
    private readonly TabPage _employeesTabPage;
    private readonly TabPage _payslipsTabPage;

    private readonly ComboBox _departmentsFilterComboBox;
    private readonly Button _saveEmployeesButton;
    private readonly DataGridView _employeesGridView;
    private readonly BindingSource _employeesBindingSource;
    private readonly DataGridViewComboBoxColumn _employeesDepartmentColumn;

    private readonly DataGridView _payslipsGridView;
    private readonly BindingSource _payslipsBindingSource;

    private readonly List<Department> _departments = new();
    private readonly Dictionary<int, string> _countryNamesById = new();

    public MainForm(PayrollDbContext dbContext)
    {
        _dbContext = dbContext;

        Text = "Система начисления зарплаты";
        Width = 1200;
        Height = 700;
        StartPosition = FormStartPosition.CenterScreen;

        _tabControl = new TabControl
        {
            Dock = DockStyle.Fill
        };

        _employeesTabPage = new TabPage("Сотрудники");
        _payslipsTabPage = new TabPage("Расчетные листы");

        _tabControl.TabPages.Add(_employeesTabPage);
        _tabControl.TabPages.Add(_payslipsTabPage);
        Controls.Add(_tabControl);

        _departmentsFilterComboBox = new ComboBox
        {
            Left = 10,
            Top = 10,
            Width = 350,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _departmentsFilterComboBox.SelectedIndexChanged += DepartmentsFilterComboBoxOnSelectedIndexChanged;

        _saveEmployeesButton = new Button
        {
            Left = 380,
            Top = 8,
            Width = 170,
            Height = 30,
            Text = "Сохранить изменения"
        };
        _saveEmployeesButton.Click += SaveEmployeesButtonOnClick;

        _employeesBindingSource = new BindingSource();
        _employeesGridView = new DataGridView
        {
            Left = 10,
            Top = 50,
            Width = 1140,
            Height = 560,
            AutoGenerateColumns = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            DataSource = _employeesBindingSource
        };

        _employeesGridView.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Employee.EmployeeId),
            HeaderText = "ID",
            ReadOnly = true,
            Width = 80
        });
        _employeesGridView.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(Employee.FullName),
            HeaderText = "ФИО",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });

        _employeesDepartmentColumn = new DataGridViewComboBoxColumn
        {
            DataPropertyName = nameof(Employee.DepartmentId),
            HeaderText = "Отдел",
            Width = 260,
            DisplayMember = nameof(DepartmentViewItem.Name),
            ValueMember = nameof(Department.DepartmentId),
            FlatStyle = FlatStyle.Flat
        };
        _employeesGridView.Columns.Add(_employeesDepartmentColumn);

        _employeesTabPage.Controls.Add(_departmentsFilterComboBox);
        _employeesTabPage.Controls.Add(_saveEmployeesButton);
        _employeesTabPage.Controls.Add(_employeesGridView);

        _payslipsBindingSource = new BindingSource();
        _payslipsGridView = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            DataSource = _payslipsBindingSource
        };

        _payslipsGridView.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(PayslipViewRow.PayslipId),
            HeaderText = "Payslip ID",
            Width = 100
        });
        _payslipsGridView.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(PayslipViewRow.Month),
            HeaderText = "Месяц",
            Width = 100
        });
        _payslipsGridView.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(PayslipViewRow.EmployeeFullName),
            HeaderText = "Сотрудник",
            Width = 260
        });
        _payslipsGridView.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(PayslipViewRow.TotalHours),
            HeaderText = "Часы",
            Width = 100
        });
        _payslipsGridView.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(PayslipViewRow.SalaryRate),
            HeaderText = "Ставка",
            Width = 100
        });
        _payslipsGridView.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(PayslipViewRow.PremiumPercentage),
            HeaderText = "Премия, %",
            Width = 100
        });

        _payslipsTabPage.Controls.Add(_payslipsGridView);

        Load += async (_, _) => await InitializeAsync();
    }

    public MainForm() : this(new PayrollDbContext())
    {
    }

    private async Task InitializeAsync()
    {
        await _dbContext.Database.EnsureCreatedAsync();
        await LoadDepartmentsAsync();
        await LoadEmployeesAsync();
        await LoadPayslipsAsync();
    }

    private async Task LoadDepartmentsAsync()
    {
        _departments.Clear();
        _countryNamesById.Clear();

        var countries = await _dbContext.Countries
            .AsNoTracking()
            .ToListAsync();
        foreach (var country in countries)
        {
            _countryNamesById[country.CountryId] = country.CountryName;
        }

        _departments.AddRange(await _dbContext.Departments
            .AsNoTracking()
            .OrderBy(d => d.DepartmentId)
            .ToListAsync());

        var departmentViewItems = _departments
            .Select(d => new DepartmentViewItem(
                d.DepartmentId,
                _countryNamesById.TryGetValue(d.CountryId, out var countryName)
                    ? $"{countryName} (Dept #{d.DepartmentId})"
                    : $"CountryId={d.CountryId} (Dept #{d.DepartmentId})"))
            .ToList();
        _employeesDepartmentColumn.DataSource = departmentViewItems;

        var filterItems = new List<DepartmentFilterItem>
        {
            new(0, "Все отделы")
        };
        filterItems.AddRange(departmentViewItems.Select(d => new DepartmentFilterItem(d.DepartmentId, d.Name)));

        _departmentsFilterComboBox.DataSource = filterItems;
        _departmentsFilterComboBox.DisplayMember = nameof(DepartmentFilterItem.Name);
        _departmentsFilterComboBox.ValueMember = nameof(DepartmentFilterItem.DepartmentId);
        _departmentsFilterComboBox.SelectedIndex = 0;
    }

    private async Task LoadEmployeesAsync(int? departmentId = null)
    {
        var query = _dbContext.Employees
            .OrderBy(e => e.FullName)
            .AsQueryable();

        if (departmentId.HasValue && departmentId.Value > 0)
        {
            query = query.Where(e => e.DepartmentId == departmentId.Value);
        }

        var employees = await query.ToListAsync();
        _employeesBindingSource.DataSource = new BindingList<Employee>(employees);
    }

    private async Task LoadPayslipsAsync()
    {
        var payslips = await _dbContext.Payslips
            .AsNoTracking()
            .Include(p => p.Employee)
            .OrderBy(p => p.Employee!.FullName)
            .ThenByDescending(p => p.Month)
            .Select(p => new PayslipViewRow
            {
                PayslipId = p.PayslipId,
                Month = p.Month.ToString("MM.yyyy"),
                EmployeeFullName = p.Employee!.FullName,
                TotalHours = p.TotalHours,
                SalaryRate = p.SalaryRate,
                PremiumPercentage = p.PremiumPercentage
            })
            .ToListAsync();

        _payslipsBindingSource.DataSource = payslips;
    }

    private async void DepartmentsFilterComboBoxOnSelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_departmentsFilterComboBox.SelectedItem is not DepartmentFilterItem selected)
        {
            return;
        }

        var selectedDepartmentId = selected.DepartmentId == 0
            ? null
            : selected.DepartmentId;
        await LoadEmployeesAsync(selectedDepartmentId);
    }

    private async void SaveEmployeesButtonOnClick(object? sender, EventArgs e)
    {
        try
        {
            _employeesGridView.EndEdit();
            _employeesBindingSource.EndEdit();

            await _dbContext.SaveChangesAsync();
            await LoadEmployeesAsync(
                _departmentsFilterComboBox.SelectedItem is DepartmentFilterItem selected && selected.DepartmentId > 0
                    ? selected.DepartmentId
                    : null);
            await LoadPayslipsAsync();

            MessageBox.Show(
                "Изменения сотрудников сохранены.",
                "Успешно",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                $"Не удалось сохранить изменения: {exception.Message}",
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private sealed record DepartmentFilterItem(int DepartmentId, string Name);
    private sealed record DepartmentViewItem(int DepartmentId, string Name);
}
