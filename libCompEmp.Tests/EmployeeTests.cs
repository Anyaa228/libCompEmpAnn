using System;
using System.Collections.Generic;
using System.Linq;
using libCompEmp;
using Xunit;

namespace libCompEmp.Tests;

public class EmployeeTests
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
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        var repo = new Repository(new ApplicationContext());
        Assert.Null(repo.AddEmployee("Ivan", new Company("Test", 1)));
    }

    [Fact]
    public void AddEmployee_ByCompanyObject_CreatesEmployee()
    {
        var (_, repo, _) = Setup();
        var company = repo.AddCompany("Test");
        var emp = repo.AddEmployee("Ivan", company!);
        Assert.NotNull(emp);
        Assert.Equal(1, emp.Id);
    }

    [Fact]
    public void AddEmployee_ByCompanyId_CreatesEmployee()
    {
        var (_, repo, _) = Setup();
        var company = repo.AddCompany("Test");
        Assert.NotNull(repo.AddEmployee("Petr", company!.Id));
    }

    [Fact]
    public void AddEmployees_AddsMultiple()
    {
        var (_, repo, _) = Setup();
        var company = repo.AddCompany("Test");
        var list = new List<Employee> { new Employee("A", 0, company!), new Employee("B", 0, company!) };
        Assert.Equal(2, repo.AddEmployees(list, company!));
        Assert.Equal(2, company!.Employees.Count);
    }

    [Fact]
    public void GetEmployees_ReturnsAll()
    {
        var (_, repo, _) = Setup();
        var company = repo.AddCompany("Test");
        repo.AddEmployee("A", company!); repo.AddEmployee("B", company!);
        Assert.Equal(2, repo.GetEmployees(company!).Count());
    }

    [Fact]
    public void GetEmployee_ById_ReturnsCorrect()
    {
        var (_, repo, _) = Setup();
        var company = repo.AddCompany("Test");
        var emp = repo.AddEmployee("A", company!);
        Assert.Equal("A", repo.GetEmployee(emp!.Id, company!.Id)!.Name);
    }

    [Fact]
    public void GetEmployee_ByInvalidIds_ReturnsNull()
    {
        var (_, repo, _) = Setup();
        var company = repo.AddCompany("Test");
        repo.AddEmployee("A", company!);
        Assert.Null(repo.GetEmployee(999, company!.Id));
        Assert.Null(repo.GetEmployee(1, 999));
    }

    [Fact]
    public void UpdateEmployee_ChangesName()
    {
        var (_, repo, _) = Setup();
        var company = repo.AddCompany("Test");
        var emp = repo.AddEmployee("Old", company!);
        repo.UpdateEmployee(new Employee("New", emp!.Id, company!), company!);
        Assert.Equal("New", repo.GetEmployee(emp.Id, company!.Id)!.Name);
    }

    [Fact]
    public void RemoveEmployee_DeletesFromCompany()
    {
        var (_, repo, _) = Setup();
        var company = repo.AddCompany("Test");
        var emp = repo.AddEmployee("ToDelete", company!);
        repo.RemoveEmployee(emp!, company!);
        Assert.Empty(company!.Employees);
    }
}