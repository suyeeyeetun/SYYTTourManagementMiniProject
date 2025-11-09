
using SYYTTourManagementMiniProject.Database.AppDbContextModels;

using var context = new AppDbContext();
        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n--- Tour Package Management ---");
            Console.WriteLine("1. Add Tour Package");
            Console.WriteLine("2. View All Packages");
            Console.WriteLine("3. Update Package");
            Console.WriteLine("4. Delete Package");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddPackage(context);
                    break;
                case "2":
                    ViewPackages(context);
                    break;
                case "3":
                    UpdatePackage(context);
                    break;
                case "4":
                    DeletePackage(context);
                    break;
                case "5":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    

    static void AddPackage(AppDbContext context)
    {
        Console.Write("Package Name: ");
        string name = Console.ReadLine();
        Console.Write("Destination: ");
        string destination = Console.ReadLine();
        Console.Write("Duration (days): ");
        int duration = int.Parse(Console.ReadLine());
        Console.Write("Price per person: ");
        decimal price = decimal.Parse(Console.ReadLine());
        Console.Write("Start Date (yyyy-MM-dd): ");
        DateTime startDate = DateTime.Parse(Console.ReadLine());
        Console.Write("End Date (yyyy-MM-dd): ");
        DateTime endDate = DateTime.Parse(Console.ReadLine());

        var package = new TblTourPackage
        {
            PackageName = name,
            Destination = destination,
            DurationDays = duration,
            PricePerPerson = price,
            StartDate = DateOnly.FromDateTime(startDate),
            EndDate = DateOnly.FromDateTime(endDate),
            CreateDateTime = DateTime.Now
        };

        context.TblTourPackages.Add(package);
        context.SaveChanges();
        Console.WriteLine("Package added.");
    }

    static void ViewPackages(AppDbContext context)
    {
        var packages = context.TblTourPackages.ToList();
        Console.WriteLine("\n--- Tour Packages ---");
        foreach (var p in packages)
        {
            Console.WriteLine($"{p.PackageId}: {p.PackageName} to {p.Destination} - {p.DurationDays} days @ {p.PricePerPerson}MMK");
        }
    }

    static void UpdatePackage(AppDbContext context)
    {
        Console.Write("Enter Package ID to update: ");
        int id = int.Parse(Console.ReadLine());
        var package = context.TblTourPackages.Find(id);

        if (package != null)
        {
            Console.Write("New Name: ");
            package.PackageName = Console.ReadLine();
            Console.Write("New Destination: ");
            package.Destination = Console.ReadLine();
            Console.Write("New Duration (days): ");
            package.DurationDays = int.Parse(Console.ReadLine());
            Console.Write("New Price per person: ");
            package.PricePerPerson = decimal.Parse(Console.ReadLine());
            Console.Write("New Start Date (yyyy-MM-dd): ");
            package.StartDate = DateOnly.FromDateTime(DateTime.Parse(Console.ReadLine()));
            Console.Write("New End Date (yyyy-MM-dd): ");
            package.EndDate = DateOnly.FromDateTime(DateTime.Parse(Console.ReadLine()));
            package.ModifiedDateTime = DateTime.Now;

            context.SaveChanges();
            Console.WriteLine("Package updated.");
        }
        else
        {
            Console.WriteLine("Package not found.");
        }
    }

    static void DeletePackage(AppDbContext context)
    {
        Console.Write("Enter Package ID to delete: ");
        int id = int.Parse(Console.ReadLine());
        var package = context.TblTourPackages.Find(id);

        if (package != null)
        {
            context.TblTourPackages.Remove(package);
            context.SaveChanges();
            Console.WriteLine("Package deleted.");
        }
        else
        {
            Console.WriteLine("Package not found.");
        }
    }