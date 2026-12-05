using System;
using System.Linq;
using libCompEmp;

namespace libCompEmpAnn;

public class Menu
{
    private readonly Repository _repo;

    public Menu(Repository repo, CEFactory factory) { _repo = repo; }

    public void Start()
    {
        while (true)
        {
            Console.Clear();
            ViewUtils.PrintSeparator();
            Console.WriteLine(" Менеджмент компаний и сотрудников");
            ViewUtils.PrintSeparator();
            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр данных");
            Console.WriteLine("4. Очистка всех данных");
            Console.WriteLine("5. Выход");

            int choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1: CompanyMenu(); break;
                case 2: EmployeeMenu(); break;
                case 3: ViewData(); break;
                case 4: ClearAllData(); break;
                case 5: return;
                default: Console.WriteLine("Неверный выбор."); break;
            }
            if (choice != 5) { Console.WriteLine("\nНажмите любую клавишу..."); Console.ReadKey(); }
        }
    }

    private void CompanyMenu()
    {
        Console.Clear(); ViewUtils.PrintHeader("Управление компаниями");
        Console.WriteLine("1. Добавить\n2. Обновить\n3. Удалить\n0. Назад");
        int choice = ConsoleInput.ReadInt("Выберите пункт: ");
        switch (choice)
        {
            case 1:
                var name = ConsoleInput.ReadString("Название: ");
                var c = _repo.AddCompany(name);
                Console.WriteLine(c != null ? $"Создана ID={c.Id}" : "Ошибка");
                break;
            case 2:
                int idUpd = ConsoleInput.ReadInt("ID компании: ");
                var compUpd = _repo.GetCompany(idUpd);
                if (compUpd != null)
                {
                    var newName = ConsoleInput.ReadString("Новое название: ");
                    _repo.UpdateCompany(new Company(newName, compUpd.Id));
                    Console.WriteLine("Обновлено.");
                }
                else Console.WriteLine("Не найдено.");
                break;
            case 3:
                int idDel = ConsoleInput.ReadInt("ID компании: ");
                var compDel = _repo.GetCompany(idDel);
                if (compDel != null) { _repo.RemoveCompany(compDel); Console.WriteLine("Удалено."); }
                else Console.WriteLine("Не найдено.");
                break;
        }
    }

    private void EmployeeMenu()
    {
        Console.Clear(); ViewUtils.PrintHeader("Управление сотрудниками");
        Console.WriteLine("1. Добавить\n2. Обновить\n3. Удалить\n0. Назад");
        int choice = ConsoleInput.ReadInt("Выберите пункт: ");
        switch (choice)
        {
            case 1:
                int cId = ConsoleInput.ReadInt("ID компании: ");
                var eName = ConsoleInput.ReadString("Имя: ");
                var e = _repo.AddEmployee(eName, cId);
                Console.WriteLine(e != null ? $"Создан ID={e.Id}" : "Ошибка");
                break;
            case 2:
                int cIdUpd = ConsoleInput.ReadInt("ID компании: ");
                int eIdUpd = ConsoleInput.ReadInt("ID сотрудника: ");
                var compUpd = _repo.GetCompany(cIdUpd);
                var empUpd = _repo.GetEmployee(eIdUpd, cIdUpd);
                if (compUpd != null && empUpd != null)
                {
                    var newName = ConsoleInput.ReadString("Новое имя: ");
                    _repo.UpdateEmployee(new Employee(newName, empUpd.Id, compUpd), compUpd);
                    Console.WriteLine("Обновлено.");
                }
                else Console.WriteLine("Не найдено.");
                break;
            case 3:
                int cIdDel = ConsoleInput.ReadInt("ID компании: ");
                int eIdDel = ConsoleInput.ReadInt("ID сотрудника: ");
                var compDel = _repo.GetCompany(cIdDel);
                var empDel = _repo.GetEmployee(eIdDel, cIdDel);
                if (compDel != null && empDel != null) { _repo.RemoveEmployee(empDel, compDel); Console.WriteLine("Удалено."); }
                else Console.WriteLine("Не найдено.");
                break;
        }
    }

    private void ViewData()
    {
        Console.Clear(); ViewUtils.PrintHeader("Просмотр данных");
        ViewUtils.PrintAllData(_repo.GetCompanies());
    }

    private void ClearAllData()
    {
        Console.Clear(); ViewUtils.PrintHeader("Очистка всех данных");
        string confirm = ConsoleInput.ReadString("Удалить ВСЁ? (y/n): ");
        if (confirm.ToLower() == "y")
        {
            foreach (var comp in _repo.GetCompanies().ToList()) _repo.RemoveCompany(comp);
            Console.WriteLine("Все данные удалены.");
        }
        else Console.WriteLine("Отменено.");
    }
}