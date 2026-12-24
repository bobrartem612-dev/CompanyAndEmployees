using libCompEmp;

namespace libCompEmp.Tests.Tests;

public class CompanyTests
{
    [Fact]
    public void AddCompany_NullFactory_ReturnsNull()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);

        // Act
        var result = repo.AddCompany("Test");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void UpdateCompany_Exists_ChangesName()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("Original Name")!;
        company.Name = "Updated Name";

        // Act
        var updated = repo.UpdateCompany(company);

        // Assert
        Assert.NotNull(updated);
        Assert.Equal("Updated Name", updated!.Name);
    }

    [Fact]
    public void RemoveCompany_RemoveExisting_CompanyCountDecreases()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        var company = repo.AddCompany("To Remove")!;
        var countBefore = context.Companies.Count;

        // Act
        repo.RemoveCompany(company);

        // Assert
        Assert.Equal(countBefore - 1, context.Companies.Count);
    }

    [Fact]
    public void GetCompanies_ReturnsAllCompanies()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Company 1");
        repo.AddCompany("Company 2");

        // Act
        var companies = repo.GetCompanies();

        // Assert
        Assert.Equal(2, companies.Count());
    }

    [Fact]
    public void GetCompany_InvalidId_ReturnsNull()
    {
        // Arrange & Act
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var result0 = repo.GetCompany(0);
        var resultNegative = repo.GetCompany(-5);

        // Assert
        Assert.Null(result0);
        Assert.Null(resultNegative);
    }

    [Fact]
    public void GetCompany_ValidId_ReturnsCompany()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Test");
        var id = context.Companies.First().Id;

        // Act
        var company = repo.GetCompany(id);

        // Assert
        Assert.NotNull(company);
        Assert.Equal("Test", company!.Name);
    }

    [Fact]
    public void AddCompanies_ClearAndReplace_CompaniesAreReplaced()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Old Company 1");
        repo.AddCompany("Old Company 2");
        var newCompanies = new List<Company>
        {
            new Company("New Company 1", 1),
            new Company("New Company 2", 2)
        };

        // Act
        var result = repo.AddCompanies(newCompanies);

        // Assert
        Assert.Equal(2, result);
        Assert.Equal(2, context.Companies.Count);
        Assert.Contains(context.Companies, c => c.Name == "New Company 1");
        Assert.Contains(context.Companies, c => c.Name == "New Company 2");
    }
}