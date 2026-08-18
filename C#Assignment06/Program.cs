namespace C_Assignment06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Part 01:
            //Question 1
            // A) Method Overloading is when i have the same method name but different parameters
            //    Method Overriding is when i have the same method name and same parameters but different implementation in the derived class
            // B) Static Binding is when the method to be called is determined at compile time. Dynamic Binding is when the method to be called is determined at runtime

            //Question 2
            // A) The sealed keyword is used to prevent a class from being inherited.
            // B) Sealed Class Prevents the entire class from being inherited, Sealed Method Prevents a specific method from being overridden
            // C) A sealed method cannot be overridden

            //Part 02:
            Driver driver = new Driver(
    1,
    "Ahmed Ali",
    "01012345678"
);

            Console.WriteLine("===== DELIVERY CENTER =====");

            string centerName;

            do
            {
                Console.Write("Enter Center Name: ");
                centerName = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(centerName))
                {
                    Console.WriteLine("Center name cannot be empty.");
                }

            } while (string.IsNullOrWhiteSpace(centerName));

            DeliveryCenter center = new DeliveryCenter(centerName);

            center.Driver = driver;

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine();

                string shipmentType;

                if (i == 0)
                {
                    shipmentType = "Standard";
                }
                else if (i == 1)
                {
                    shipmentType = "Express";
                }
                else
                {
                    shipmentType = "International";
                }

                Console.WriteLine($"===== {shipmentType} Shipment =====");

                string trackingCode;

                do
                {
                    Console.Write("Tracking Code: ");
                    trackingCode = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(trackingCode))
                    {
                        Console.WriteLine("Tracking Code cannot be empty.");
                    }

                } while (string.IsNullOrWhiteSpace(trackingCode));

                string description;

                do
                {
                    Console.Write("Description: ");
                    description = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(description))
                    {
                        Console.WriteLine("Description cannot be empty.");
                    }

                } while (string.IsNullOrWhiteSpace(description));

                double weight;

                while (true)
                {
                    Console.Write("Weight: ");

                    if (double.TryParse(Console.ReadLine(), out weight) &&
                        weight > 0)
                    {
                        break;
                    }

                    Console.WriteLine("Weight must be a valid number greater than 0.");
                }

                double deliveryFee;

                while (true)
                {
                    Console.Write("Delivery Fee: ");

                    if (double.TryParse(Console.ReadLine(), out deliveryFee) &&
                        deliveryFee > 0)
                    {
                        break;
                    }

                    Console.WriteLine("Delivery Fee must be a valid number greater than 0.");
                }

                string city;

                do
                {
                    Console.Write("City: ");
                    city = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(city))
                    {
                        Console.WriteLine("City cannot be empty.");
                    }

                } while (string.IsNullOrWhiteSpace(city));

                string street;

                do
                {
                    Console.Write("Street: ");
                    street = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(street))
                    {
                        Console.WriteLine("Street cannot be empty.");
                    }

                } while (string.IsNullOrWhiteSpace(street));

                int buildingNumber;

                while (true)
                {
                    Console.Write("Building Number: ");

                    if (int.TryParse(Console.ReadLine(), out buildingNumber) &&
                        buildingNumber > 0)
                    {
                        break;
                    }

                    Console.WriteLine("Building Number must be a valid number greater than 0.");
                }

                DeliveryAddress address = new DeliveryAddress(
                    city,
                    street,
                    buildingNumber
                );

                if (i == 0)
                {
                    StandardShipment standardShipment =
                        new StandardShipment(
                            trackingCode,
                            description,
                            weight,
                            deliveryFee,
                            address
                        );

                    center.AddShipment(standardShipment);
                }
                else if (i == 1)
                {
                    decimal extraFee;

                    while (true)
                    {
                        Console.Write("Extra Fee: ");

                        if (decimal.TryParse(Console.ReadLine(), out extraFee) &&
                            extraFee >= 0)
                        {
                            break;
                        }

                        Console.WriteLine("Extra Fee must be a valid number 0 or greater.");
                    }

                    ExpressShipment expressShipment =
                        new ExpressShipment(
                            trackingCode,
                            description,
                            weight,
                            deliveryFee,
                            address,
                            extraFee
                        );

                    center.AddShipment(expressShipment);
                }
                else
                {
                    string destinationCountry;

                    do
                    {
                        Console.Write("Destination Country: ");
                        destinationCountry = Console.ReadLine() ?? "";

                        if (string.IsNullOrWhiteSpace(destinationCountry))
                        {
                            Console.WriteLine("Destination Country cannot be empty.");
                        }

                    } while (string.IsNullOrWhiteSpace(destinationCountry));

                    decimal customsFee;

                    while (true)
                    {
                        Console.Write("Customs Fee: ");

                        if (decimal.TryParse(Console.ReadLine(), out customsFee) &&
                            customsFee >= 0)
                        {
                            break;
                        }

                        Console.WriteLine("Customs Fee must be a valid number 0 or greater.");
                    }

                    InternationalShipment internationalShipment =
                        new InternationalShipment(
                            trackingCode,
                            description,
                            weight,
                            deliveryFee,
                            address,
                            destinationCountry,
                            customsFee
                        );

                    center.AddShipment(internationalShipment);
                }
            }

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine($"       {center.CenterName}");
            Console.WriteLine("==========================================");

            center.PrintAllShipments();

            Console.WriteLine();
            Console.WriteLine("===== DELIVERY HELPER =====");

            for (int i = 0; i < center.Shipments.Length; i++)
            {
                if (center.Shipments[i] != null)
                {
                    DeliveryHelper.PrintShipmentDetails(center.Shipments[i]);
                }
            }

            Console.WriteLine();
            Console.WriteLine("===== UPDATE WEIGHT =====");

            Shipment firstShipment = center[0];

            if (firstShipment != null)
            {
                Console.WriteLine($"Original Weight: {firstShipment.WeightProperty}");

                firstShipment.UpdateWeight(20);

                Console.WriteLine(
                    $"After UpdateWeight(double): {firstShipment.WeightProperty}"
                );

                firstShipment.UpdateWeight(10, 2);

                Console.WriteLine(
                    $"After UpdateWeight(double, double): {firstShipment.WeightProperty}"
                );
            }

            Console.WriteLine();
            Console.WriteLine("===== MIXED SHIPMENT ARRAY =====");

            Shipment[] mixedShipments =
            {
    center[0],
    center[1],
    center[2]
};

            for (int i = 0; i < mixedShipments.Length; i++)
            {
                if (mixedShipments[i] != null)
                {
                    mixedShipments[i].PrintShipment();
                }
            }

            Console.WriteLine();
            Console.WriteLine("===== SEALED CLASS =====");

            CompletedShipment completedShipment =
                new CompletedShipment(
                    "CMP001",
                    "Completed Package",
                    10,
                    80,
                    new DeliveryAddress(
                        "Cairo",
                        "Nasr City",
                        15
                    )
                );

            completedShipment.PrintShipment();

            Console.WriteLine();
            Console.WriteLine("===== SEALED METHOD =====");

            PriorityInternationalShipment priorityShipment =
                new PriorityInternationalShipment(
                    "PRI001",
                    "Priority International Package",
                    12,
                    120,
                    new DeliveryAddress(
                        "Cairo",
                        "Airport Road",
                        20
                    ),
                    "France",
                    60
                );

            priorityShipment.GenerateCustomsReport();

            Console.WriteLine();
            Console.WriteLine("===== SEARCH SHIPMENT =====");

            string searchCode;

            do
            {
                Console.Write("Enter Tracking Code to Search: ");
                searchCode = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(searchCode))
                {
                    Console.WriteLine("Tracking Code cannot be empty.");
                }

            } while (string.IsNullOrWhiteSpace(searchCode));

            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine();
                Console.WriteLine("Shipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine();
            Console.WriteLine("===== REMOVE SHIPMENT =====");

            string removeCode;

            do
            {
                Console.Write("Enter Tracking Code to Remove: ");
                removeCode = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(removeCode))
                {
                    Console.WriteLine("Tracking Code cannot be empty.");
                }

            } while (string.IsNullOrWhiteSpace(removeCode));

            bool removed = center.RemoveShipment(removeCode);

            if (removed)
            {
                Console.WriteLine("Shipment removed successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("       Remaining Shipments");
            Console.WriteLine("==========================================");

            center.PrintAllShipments();

        }

    }
    }
