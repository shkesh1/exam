# PayrollWinFormsApp

Windows Forms приложение на **.NET 8** с использованием **Entity Framework Core (SQL Server)** для работы с таблицами:

- Countries
- Departments
- Employees
- Payslips

## Реализованные функции

1. Просмотр сотрудников через `DataGridView`.
2. Редактирование сотрудников (`FullName`, `DepartmentId`) в `DataGridView`.
3. Фильтрация сотрудников по отделам.
4. Просмотр расчетных листов по сотрудникам, где отображается `FullName` вместо `EmployeeId`.

## Подготовка базы данных

1. Создайте базу в MS SQL Server.
2. Выполните скрипт:

```sql
database/create_payroll_tables.sql
```

## Настройка подключения

По умолчанию используется строка подключения:

```text
Server=localhost;Database=PayrollDb;Trusted_Connection=True;TrustServerCertificate=True
```

При необходимости измените ее в файле `PayrollWinFormsApp/PayrollDbContext.cs`.

## Важно по структуре Departments

Таблица `Departments` хранит ссылку на страну как `CountryId` (FK на `Countries.CountryId`), а не название страны.

## Запуск

Откройте папку `PayrollWinFormsApp` как C# проект и запустите приложение в Visual Studio / Rider под Windows.
