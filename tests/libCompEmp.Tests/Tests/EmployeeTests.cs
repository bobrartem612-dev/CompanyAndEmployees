using libCompEmp;
using Xunit;

namespace libCompEmp.Tests.Tests;

public class EmployeeTests
{
    [Fact]
    public void AddEmployee_StringAndCompany_NullFactory_ReturnsNull()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var company = new Company("Test Company", 1);

        // Act
        var result = repo.AddEmployee("John Doe", company);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void AddEmployee_StringAndCompanyId_ValidFactory_CreatesEmployee()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Test Company");

        // Act — сначала получаем ID компании из контекста (она может быть изменена фабрикой)
        var companyId = context.Companies.First().Id;
        var employee = repo.AddEmployee("John Doe", companyId);

        // Assert
        Assert.NotNull(employee);
        Assert.Equal("John Doe", employee!.Name);
    }

    [Fact]
    public void AddEmployees_ListAndCompany_ReplacesEmployees()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test Company")!;
        var companyId = context.Companies.First().Id;
        var list = new List<Employee>
        {
            new Employee("John", 1, companyId),
            new Employee("Jane", 2, companyId)
        };

        // Act
        var result = repo.AddEmployees(list, company);

        // Assert
        Assert.Equal(2, result);
        Assert.Equal(2, company.Employees.Count);
    }

    [Fact]
    public void UpdateEmployee_Exists_ChangesName()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test Company")!;
        var companyId = context.Companies.First().Id;
        var employee = repo.AddEmployee("Original Name", companyId)!;
        employee.Name = "Updated Name";

        // Act
        var updated = repo.UpdateEmployee(employee, company);

        // Assert
        Assert.NotNull(updated);
        Assert.Equal("Updated Name", updated!.Name);
    }

    [Fact]
    public void RemoveEmployee_RemoveExisting_EmployeeCountDecreases()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test Company")!;
        var companyId = context.Companies.First().Id;
        var employee = repo.AddEmployee("John Doe", companyId)!;
        var countBefore = company.Employees.Count;

        // Act
        repo.RemoveEmployee(employee, company);

        // Assert
        Assert.Equal(countBefore - 1, company.Employees.Count);
    }

    [Fact]
    public void GetEmployees_ReturnsAllEmployees()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test Company")!;
        var companyId = context.Companies.First().Id;
        repo.AddEmployee("John Doe", companyId);
        repo.AddEmployee("Jane Doe", companyId);

        // Act
        var employees = repo.GetEmployees(company);

        // Assert
        Assert.Equal(2, employees.Count());
    }

    [Fact]
    public void GetEmployee_InvalidIds_ReturnsNull()
    {
        // Arrange & Act
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var result1 = repo.GetEmployee(0, 1);
        var result2 = repo.GetEmployee(-5, -1);

        // Assert
        Assert.Null(result1);
        Assert.Null(result2);
    }

    [Fact]
    public void GetEmployee_ValidIds_ReturnsEmployee()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Test Company")!;
        var companyId = context.Companies.First().Id;
        var added = repo.AddEmployee("John Doe", companyId)!;

        // Act
        var found = repo.GetEmployee(added.Id, companyId);

        // Assert
        Assert.NotNull(found);
        Assert.Equal(added.Id, found!.Id);
        Assert.Equal("John Doe", found.Name);
    }
}