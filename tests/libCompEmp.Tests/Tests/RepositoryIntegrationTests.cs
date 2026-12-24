using libCompEmp;

namespace libCompEmp.Tests.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void AddCompany_AddEmployees_GetEmployees_ReturnsThemAll()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var techCorp = repo.AddCompany("TechCorp")!;
        var softTech = repo.AddCompany("SoftTech")!;
        var techCorpId = context.Companies.First(c => c.Name == "TechCorp").Id;
        var softTechId = context.Companies.First(c => c.Name == "SoftTech").Id;

        var alice = repo.AddEmployee("Alice", techCorpId)!;
        var bob = repo.AddEmployee("Bob", techCorpId)!;
        var charlie = repo.AddEmployee("Charlie", softTechId)!;

        // Act
        var companies = repo.GetCompanies().ToList();
        var techEmployees = repo.GetEmployees(techCorp).ToList();
        var softEmployees = repo.GetEmployees(softTech).ToList();
        var foundAlice = repo.GetEmployee(alice.Id, techCorpId);
        var foundCharlie = repo.GetEmployee(charlie.Id, softTechId);

        // Assert
        Assert.Equal(2, companies.Count);
        Assert.Equal(2, techEmployees.Count);
        Assert.Equal(1, softEmployees.Count);
        Assert.NotNull(foundAlice);
        Assert.Equal("Alice", foundAlice!.Name);
        Assert.NotNull(foundCharlie);
        Assert.Equal("Charlie", foundCharlie!.Name);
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
            new Company("Company 1", 1),
            new Company("Company 2", 2),
            new Company("Company 3", 3)
        };

        // Act
        var result = repo.AddCompanies(newCompanies);

        // Assert
        Assert.Equal(3, result);
        Assert.Equal(3, context.Companies.Count);
    }
}