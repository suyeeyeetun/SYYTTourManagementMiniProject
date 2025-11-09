
using Microsoft.EntityFrameworkCore;
using SYYTTourManagementMiniProject.Database.AppDbContextModels;

using var context = new AppDbContext();
        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n--- Booking Management Menu ---");
            Console.WriteLine("1. Add Booking");
            Console.WriteLine("2. View All Bookings");
            Console.WriteLine("3. Update Booking");
            Console.WriteLine("4. Delete Booking");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddBooking(context);
                    break;
                case "2":
                    ViewBookings(context);
                    break;
                case "3":
                    UpdateBooking(context);
                    break;
                case "4":
                    DeleteBooking(context);
                    break;
                case "5":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    

    static void AddBooking(AppDbContext context)
{
    Console.Write("Customer ID: ");
    int customerId = int.Parse(Console.ReadLine());

    Console.Write("Package ID: ");
    int packageId = int.Parse(Console.ReadLine());

    // Fetch the selected package
    var package = context.TblTourPackages.Find(packageId);
    if (package == null)
    {
        Console.WriteLine("Package not found.");
        return;
    }

    Console.Write("Booking Date (yyyy-MM-dd): ");
    DateTime bookingDate = DateTime.Parse(Console.ReadLine());

    Console.Write("Number of People: ");
    int people = int.Parse(Console.ReadLine());

    // Auto-calculate total amount
    decimal totalAmount = people * package.PricePerPerson;

    Console.Write("Booking Status: ");
    string status = Console.ReadLine();

    var booking = new TblBooking
    {
        CustomerId = customerId,
        PackageId = packageId,
        BookingDate = bookingDate,
        NumberOfPeople = people,
        TotalAmount = totalAmount,
        BookingStatus = status,
        CreateDateTime = DateTime.Now
    };

    context.TblBookings.Add(booking);
    context.SaveChanges();
    Console.WriteLine($"Booking added. Total Amount: {totalAmount}MMK");
}

static void ViewBookings(AppDbContext context)
    {
        //var bookings = context.TblBookings.ToList();
        //Console.WriteLine("\n--- Booking List ---");
    //foreach (var b in bookings)
    //{
    //    Console.WriteLine($"{b.BookingId}: Customer {b.CustomerId}, Package {b.PackageId}, {b.BookingDate:yyyy-MM-dd}, {b.NumberOfPeople} people, {b.TotalAmount:C}, Status: {b.BookingStatus}");
    //}
    var bookings = context.TblBookings
.Include(b => b.Customer)
.Include(b => b.Package)
.ToList();
    Console.WriteLine("\n--- Booking List ---");

    foreach (var b in bookings)
    {
        Console.WriteLine($"{b.BookingId}: {b.Customer.FullName} booked {b.Package.PackageName} on {b.BookingDate:yyyy-MM-dd}, {b.NumberOfPeople} people, {b.TotalAmount}MMK, Status: {b.BookingStatus}");
    }
}

    static void UpdateBooking(AppDbContext context)
    {
        Console.Write("Enter Booking ID to update: ");
        int id = int.Parse(Console.ReadLine());
        var booking = context.TblBookings.Find(id);

        if (booking != null)
        {
            Console.Write("New Booking Date (yyyy-MM-dd): ");
            booking.BookingDate = DateTime.Parse(Console.ReadLine());
            Console.Write("New Number of People: ");
            booking.NumberOfPeople = int.Parse(Console.ReadLine());
            Console.Write("New Total Amount: ");
            booking.TotalAmount = decimal.Parse(Console.ReadLine());
            Console.Write("New Booking Status: ");
            booking.BookingStatus = Console.ReadLine();
            booking.ModifiedDateTime = DateTime.Now;

            context.SaveChanges();
            Console.WriteLine("Booking updated.");
        }
        else
        {
            Console.WriteLine("Booking not found.");
        }
    }

    static void DeleteBooking(AppDbContext context)
    {
        Console.Write("Enter Booking ID to delete: ");
        int id = int.Parse(Console.ReadLine());
        var booking = context.TblBookings.Find(id);

        if (booking != null)
        {
            context.TblBookings.Remove(booking);
            context.SaveChanges();
            Console.WriteLine("Booking deleted.");
        }
        else
        {
            Console.WriteLine("Booking not found.");
        }
    }
