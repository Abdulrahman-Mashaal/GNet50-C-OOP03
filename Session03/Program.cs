using Session03.Practical;

namespace Session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // a) Create a Driver (exists on its own, before any center)
            Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");

            // b) Create a DeliveryCenter
            DeliveryCenter center = new DeliveryCenter("Delivery Center");

            // c) Assign the Driver to the DeliveryCenter (aggregation)
            center.Driver = driver;

            // d) Create one StandardShipment
            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 3, 80,
                new DeliveryAddress("Cairo", "Tahrir Street", 10));

            // e) Create one ExpressShipment
            ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile Phone", 2, 60,
                new DeliveryAddress("Giza", "Haram Street", 25), 30);

            // f) Create one InternationalShipment
            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8, 120,
                new DeliveryAddress("Berlin", "Main Street", 7), "Germany", 100);

            // g) Add all shipments to the DeliveryCenter
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // h) Print all shipments using PrintAllShipments()
            PrintHeader(center.CenterName);
            Console.WriteLine($"\nDriver : {center.Driver.FullName}");
            Console.WriteLine("\n----------------------------------------\n");
            center.PrintAllShipments();

            // i) Call DeliveryHelper.PrintShipmentDetails() for each shipment
            PrintHeader("Printing Using DeliveryHelper...");
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine("\nStandard Shipment Printed Successfully.\n");
            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine("\nExpress Shipment Printed Successfully.\n");
            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine("\nInternational Shipment Printed Successfully.");

            // j) Demonstrate both versions of UpdateWeight() (method overloading)
            PrintHeader("Updating Weight...");
            Console.WriteLine($"\nOriginal Weight : {standard.Weight} KG");
            standard.UpdateWeight(5);          // version 1: new weight
            Console.WriteLine($"\nUpdated Weight : {standard.Weight} KG");
            standard.UpdateWeight(5, 0.5m);    // version 2: new weight + extra packing weight
            Console.WriteLine($"\nUpdated Weight After Packing : {standard.Weight} KG");

            // k) Shipment[] holding mixed types, printed in one loop (dynamic binding)
            PrintHeader("Printing Using Shipment[]...");
            Shipment[] shipments = { standard, express, international };
            foreach (Shipment shipment in shipments)
            {
                Console.WriteLine();
                shipment.PrintShipment();
            }

            // l) Demonstrate the sealed class and the sealed method
            PrintHeader("Sealed Class and Sealed Method");

            // Sealed class: CompletedShipment can be used like any other shipment,
            // but no class can inherit from it:
            // class ArchivedShipment : CompletedShipment { }      // compile error CS0509
            Console.WriteLine();
            CompletedShipment completed = new CompletedShipment(
                "SH004", "Books", 4, 50,
                new DeliveryAddress("Alexandria", "Corniche Street", 3));
            completed.PrintShipment();

            // Sealed method: the sealed override runs through an InternationalShipment reference,
            // but a child of PriorityInternationalShipment cannot override it again:
            // public override void GenerateCustomsReport() { }    // compile error CS0239
            Console.WriteLine();
            InternationalShipment priority = new PriorityInternationalShipment(
                "SH005", "Camera", 2, 100,
                new DeliveryAddress("Paris", "Station Street", 12), "France", 50);
            priority.GenerateCustomsReport();

            Console.WriteLine("\n========================================");
        }

        #region Helpers

        static void PrintHeader(string title)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine(title);
            Console.WriteLine("========================================");
        }

        #endregion
    }
}
