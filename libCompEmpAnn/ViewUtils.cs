using System;
using System.Collections.Generic;
using System.Linq;
using libCompEmp;

namespace libCompEmpAnn;

public static class ViewUtils
{
    public static void PrintSeparator() => Console.WriteLine("═══════════════════════════════════════");

    public static void PrintHeader(string title)
    {
        PrintSeparator();
        Console.WriteLine($" {title}");
        PrintSeparator();
    }

    public static void PrintAllData(IEnumerable<Company> companies)
    {
        var companyList = companies.ToList();
        Console.WriteLine($"Всего компаний: {companyList.Count}");
        if (!companyList.Any())
        {
            Console.WriteLine("Список пуст.");
            PrintSeparator();
            return;
        }
        foreach (var company in companyList)
        {
            Console.WriteLine($"[ID: {company.Id}] {company.Name} (сотрудников: {company.Employees.Count})");
            foreach (var emp in company.Employees)
                Console.WriteLine($" [Emp.ID: {emp.Id}] {emp.Name} → Компания: [{company.Name}]");
        }
        PrintSeparator();
    }
}