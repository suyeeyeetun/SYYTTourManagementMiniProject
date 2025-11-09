

using System;
using SYYTTourManagementMiniProject.Database.AppDbContextModels;

using var context = new AppDbContext();
bool exit = false;

while (!exit)
{
    Console.WriteLine("\n--- Customer Management Menu ---");
    Console.WriteLine("1. Add Customer");
    Console.WriteLine("2. View All Customers");
    Console.WriteLine("3. Update Customer");
    Console.WriteLine("4. Delete Customer");
    Console.WriteLine("5. Exit");
    Console.Write("Choose an option: ");
    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            AddCustomer(context);
            break;
        case "2":
            ViewCustomers(context);
            break;
        case "3":
            UpdateCustomer(context);
            break;
        case "4":
            DeleteCustomer(context);
            break;
        case "5":
            exit = true;
            break;
        default:
            Console.WriteLine("Invalid option.");
            break;
    }

}

static void AddCustomer(AppDbContext context)
{
    Console.Write("Full Name: ");
    string name = Console.ReadLine();
    Console.Write("Email: ");
    string email = Console.ReadLine();

    var customer = new TblCustomer
    {
        FullName = name,
        Email = email,
        CreateDateTime = DateTime.Now
    };

    context.TblCustomers.Add(customer);
    context.SaveChanges();
    Console.WriteLine("Customer added.");
}

static void ViewCustomers(AppDbContext context)
{
    var customers = context.TblCustomers.ToList();
    Console.WriteLine("\n--- Customer List ---");
    foreach (var c in customers)
    {
        Console.WriteLine($"{c.CustomerId}: {c.FullName} - {c.Email}");
    }
}

static void UpdateCustomer(AppDbContext context)
{
    Console.Write("Enter Customer ID to update: ");
    int id = int.Parse(Console.ReadLine());
    var customer = context.TblCustomers.Find(id);

    if (customer != null)
    {
        Console.Write("New Full Name: ");
        customer.FullName = Console.ReadLine();
        Console.Write("New Email: ");
        customer.Email = Console.ReadLine();
        customer.ModifiedDateTime = DateTime.Now;

        context.SaveChanges();
        Console.WriteLine("Customer updated.");
    }
    else
    {
        Console.WriteLine("Customer not found.");
    }
}

static void DeleteCustomer(AppDbContext context)
{
    Console.Write("Enter Customer ID to delete: ");
    int id = int.Parse(Console.ReadLine());
    var customer = context.TblCustomers.Find(id);

    if (customer != null)
    {
        context.TblCustomers.Remove(customer);
        context.SaveChanges();
        Console.WriteLine("Customer deleted.");
    }
    else
    {
        Console.WriteLine("Customer not found.");
    }
}
