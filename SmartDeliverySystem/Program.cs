
using System;
using SmartDeliverySystem;

class Program
{
    static void Main(string[] args)
    {
        DeliveryCenter center = new DeliveryCenter();

        // Enter Delivery Center Name
        Console.Write("Enter Center Name: ");
        center.CenterName = Console.ReadLine();

        // 1. Standard Shipment
        Console.WriteLine("\nEnter Standard Shipment");

        Console.Write("Tracking Code: ");
        string code1 = Console.ReadLine();

        Console.Write("Description: ");
        string desc1 = Console.ReadLine();

        Console.Write("Weight: ");
        double weight1 = double.Parse(Console.ReadLine());

        Console.Write("Delivery Fee: ");
        decimal fee1 = decimal.Parse(Console.ReadLine());

        Console.Write("City: ");
        string city1 = Console.ReadLine();

        Console.Write("Street: ");
        string street1 = Console.ReadLine();

        Console.Write("Building Number: ");
        int building1 = int.Parse(Console.ReadLine());

        DeliveryAddress address1 =
            new DeliveryAddress(city1, street1, building1);

        StandardShipment standard =
            new StandardShipment(code1, desc1, weight1, fee1, address1);

        center.AddShipment(standard);


        // 2. Express Shipment
        Console.WriteLine("\nEnter Express Shipment");

        Console.Write("Tracking Code: ");
        string code2 = Console.ReadLine();

        Console.Write("Description: ");
        string desc2 = Console.ReadLine();

        Console.Write("Weight: ");
        double weight2 = double.Parse(Console.ReadLine());

        Console.Write("Delivery Fee: ");
        decimal fee2 = decimal.Parse(Console.ReadLine());

        Console.Write("City: ");
        string city2 = Console.ReadLine();

        Console.Write("Street: ");
        string street2 = Console.ReadLine();

        Console.Write("Building Number: ");
        int building2 = int.Parse(Console.ReadLine());

        Console.Write("Extra Fee: ");
        decimal extraFee = decimal.Parse(Console.ReadLine());

        DeliveryAddress address2 =
            new DeliveryAddress(city2, street2, building2);

        ExpressShipment express =
            new ExpressShipment(code2, desc2, weight2, fee2,
                                address2, extraFee);

        center.AddShipment(express);


        // 3. International Shipment
        Console.WriteLine("\nEnter International Shipment");

        Console.Write("Tracking Code: ");
        string code3 = Console.ReadLine();

        Console.Write("Description: ");
        string desc3 = Console.ReadLine();

        Console.Write("Weight: ");
        double weight3 = double.Parse(Console.ReadLine());

        Console.Write("Delivery Fee: ");
        decimal fee3 = decimal.Parse(Console.ReadLine());

        Console.Write("City: ");
        string city3 = Console.ReadLine();

        Console.Write("Street: ");
        string street3 = Console.ReadLine();

        Console.Write("Building Number: ");
        int building3 = int.Parse(Console.ReadLine());

        Console.Write("Destination Country: ");
        string country = Console.ReadLine();

        Console.Write("Customs Fee: ");
        decimal customsFee = decimal.Parse(Console.ReadLine());

        DeliveryAddress address3 =
            new DeliveryAddress(city3, street3, building3);

        InternationalShipment international =
            new InternationalShipment(code3, desc3, weight3, fee3,
                                      address3, country, customsFee);

        center.AddShipment(international);


        // Print All Shipments
        Console.WriteLine("\n===== All Shipments =====");
        center.PrintAllShipments();


        // Search for Shipment
        Console.Write("\nEnter Tracking Code to Search: ");
        string searchCode = Console.ReadLine();

        Shipment found = center[searchCode];

        if (found != null)
        {
            Console.WriteLine("\nShipment Found:");
            found.PrintShipment();
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }


        // Remove Shipment
        Console.Write("\nEnter Tracking Code to Remove: ");
        string removeCode = Console.ReadLine();

        bool removed = center.RemoveShipment(removeCode);

        if (removed)
        {
            Console.WriteLine("Shipment removed successfully.");
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }


        // Print Remaining Shipments
        Console.WriteLine("\n===== Remaining Shipments =====");
        center.PrintAllShipments();


        // DeliveryAddress Struct Copy Test
        DeliveryAddress originalAddress =
            new DeliveryAddress("Cairo", "Tahrir Street", 15);

        DeliveryAddress copiedAddress = originalAddress;

        copiedAddress.City = "Giza";

        Console.WriteLine("\nOriginal Address: " +
            originalAddress.GetFullAddress());

        Console.WriteLine("Copied Address: " +
            copiedAddress.GetFullAddress());
    }
}
