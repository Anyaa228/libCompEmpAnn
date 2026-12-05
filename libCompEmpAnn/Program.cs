using libCompEmp;

namespace libCompEmpAnn;

class Program
{
    static void Main(string[] args)
    {
        using var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        var menu = new Menu(repo, factory);
        menu.Start();
    }
}