using System;
using System.Collections.Generic;
using System.Linq;
using libCompEmp;
using Xunit;

namespace libCompEmp.Tests;

public class CompanyTests
{
    private (ApplicationContext context, Repository repo, CEFactory factory) Setup()
    {
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        return (context, repo, factory);
    }

    [Fact]
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        var repo = new Repository(new ApplicationContext());
        Assert.Null(repo.AddCompany("Test"));
    }

    [Fact]
    public void AddCompany_WithFactory_CreatesCompanyWithId1()
    {
        var (_, repo, _) = Setup();
        var result = repo.AddCompany("Test");
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
    }

    [Fact]
    public void AddCompanies_AddsMultipleAndAssignsSequentialIds()
    {
        var (_, repo, _) = Setup();
        var list = new List<Company> { new Company("A", 0), new Company("B", 0) };
        Assert.Equal(2, repo.AddCompanies(list));
        var comps = repo.GetCompanies().ToList();
        Assert.Equal(1, comps[0].Id);
        Assert.Equal(2, comps[1].Id);
    }

    [Fact]
    public void GetCompanies_ReturnsAllCompanies()
    {
        var (_, repo, _) = Setup();
        repo.AddCompany("A"); repo.AddCompany("B");
        Assert.Equal(2, repo.GetCompanies().Count());
    }

    [Fact]
    public void GetCompany_ById_ReturnsCorrectCompany()
    {
        var (_, repo, _) = Setup();
        var added = repo.AddCompany("A");
        Assert.Equal("A", repo.GetCompany(added!.Id)!.Name);
    }

    [Fact]
    public void GetCompany_ByInvalidId_ReturnsNull()
    {
        var (_, repo, _) = Setup();
        Assert.Null(repo.GetCompany(999));
    }

    [Fact]
    public void UpdateCompany_ChangesName()
    {
        var (_, repo, _) = Setup();
        var company = repo.AddCompany("OldName");
        repo.UpdateCompany(new Company("NewName", company!.Id));
        Assert.Equal("NewName", repo.GetCompany(company.Id)!.Name);
    }

    [Fact]
    public void RemoveCompany_DeletesFromContext()
    {
        var (_, repo, _) = Setup();
        var company = repo.AddCompany("ToDelete");
        repo.RemoveCompany(company!);
        Assert.Null(repo.GetCompany(company!.Id));
    }
}