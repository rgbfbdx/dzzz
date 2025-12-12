using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    class Firma
    {
        public string Name { get; set; }
        public DateTime FoundationDate { get; set; }
        public string BusinessProfile { get; set; }
        public string DirectorFullName { get; set; }
        public int EmployeeCount { get; set; }
        public string Address { get; set; }

        public override string ToString()
        {
            return $"{Name}, {BusinessProfile}, Директор: {DirectorFullName}, Співробітників: {EmployeeCount}, Адреса: {Address}, Заснована: {FoundationDate.ToShortDateString()}";
        }
    }

    static void Main()
    {
        var firms = new List<Firma>
        {
            new Firma { Name="FoodCorp", FoundationDate=DateTime.Now.AddYears(-5), BusinessProfile="Marketing", DirectorFullName="John White", EmployeeCount=150, Address="London"},
            new Firma { Name="TechIT", FoundationDate=DateTime.Now.AddYears(-3), BusinessProfile="IT", DirectorFullName="Alice Black", EmployeeCount=250, Address="New York"},
            new Firma { Name="MarketingPro", FoundationDate=DateTime.Now.AddYears(-1), BusinessProfile="Marketing", DirectorFullName="Peter Green", EmployeeCount=50, Address="London"},
            new Firma { Name="WhiteFood", FoundationDate=DateTime.Now.AddDays(-123), BusinessProfile="Food", DirectorFullName="Mary Black", EmployeeCount=120, Address="Paris"},
            new Firma { Name="ITSolutions", FoundationDate=DateTime.Now.AddYears(-4), BusinessProfile="IT", DirectorFullName="Steve White", EmployeeCount=80, Address="London"}
        };

        var allFirms = firms.ToList();
        Console.WriteLine("Всі фірми:");
        allFirms.ForEach(f => Console.WriteLine(f));


        var foodFirms = firms.Where(f => f.Name.Contains("Food")).ToList();
        Console.WriteLine("\nФірми з Food у назві:");
        foodFirms.ForEach(f => Console.WriteLine(f));

        var marketingFirms = firms.Where(f => f.BusinessProfile == "Marketing").ToList();
        Console.WriteLine("\nФірми у галузі Marketing:");
        marketingFirms.ForEach(f => Console.WriteLine(f));

        var marketingOrIT = firms.Where(f => f.BusinessProfile == "Marketing" || f.BusinessProfile == "IT").ToList();
        Console.WriteLine("\nФірми у Marketing або IT:");
        marketingOrIT.ForEach(f => Console.WriteLine(f));

        var employeesMore100 = firms.Where(f => f.EmployeeCount > 100).ToList();
        Console.WriteLine("\nФірми з кількістю співробітників >100:");
        employeesMore100.ForEach(f => Console.WriteLine(f));

        var employees100to300 = firms.Where(f => f.EmployeeCount >= 100 && f.EmployeeCount <= 300).ToList();
        Console.WriteLine("\nФірми з кількістю співробітників від 100 до 300:");
        employees100to300.ForEach(f => Console.WriteLine(f));

        var inLondon = firms.Where(f => f.Address == "London").ToList();
        Console.WriteLine("\nФірми в Лондоні:");
        inLondon.ForEach(f => Console.WriteLine(f));

        var directorWhite = firms.Where(f => f.DirectorFullName.Contains("White")).ToList();
        Console.WriteLine("\nФірми з директором White:");
        directorWhite.ForEach(f => Console.WriteLine(f));

        var olderThan2Years = firms.Where(f => f.FoundationDate <= DateTime.Now.AddYears(-2)).ToList();
        Console.WriteLine("\nФірми засновані більше двох років тому:");
        olderThan2Years.ForEach(f => Console.WriteLine(f));

        var founded123DaysAgo = firms.Where(f => (DateTime.Now - f.FoundationDate).Days == 123).ToList();
        Console.WriteLine("\nФірми засновані 123 дні тому:");
        founded123DaysAgo.ForEach(f => Console.WriteLine(f));

        var blackAndWhite = firms.Where(f => f.DirectorFullName.Contains("Black") && f.Name.Contains("White")).ToList();
        Console.WriteLine("\nФірми з директором Black і назвою містить White:");
        blackAndWhite.ForEach(f => Console.WriteLine(f));
    }
}
