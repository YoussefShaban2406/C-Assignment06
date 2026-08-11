namespace C_Assignment06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Question01
            // A) A struct is considered a value type, while a class is considered a reference type.
            // B) Because Classes are reference types, they are stored on the heap and also they Support inheritance, Encapsulation and polymorphism.

            //Question02
            // A) Shipment is the Parent Class.
            // B) ExpressShipment is the Child Class.
            // C) TrackingCode is inherited from the Parent Class Shipment.
            // D) Because it comprehend the idea of not repeating code.

            //Question03
            Console.Write("Enter Center Name: ");
            string centerName = Console.ReadLine() ?? "";

            DeliveryCenter center = new DeliveryCenter(centerName);

            Console.WriteLine("\n===== Standard Shipment =====");

            Console.Write("Tracking Code: ");
            string standardTrackingCode = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string standardDescription = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            double standardWeight = double.Parse(Console.ReadLine() ?? "0");

            Console.Write("Delivery Fee: ");
            double standardDeliveryFee = double.Parse(Console.ReadLine() ?? "0");

            Console.Write("City: ");
            string standardCity = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string standardStreet = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int standardBuildingNumber =
                int.Parse(Console.ReadLine() ?? "0");

            DeliveryAddress standardAddress =
                new DeliveryAddress(
                    standardCity,
                    standardStreet,
                    standardBuildingNumber
                );

            StandardShipment standardShipment =
                new StandardShipment(
                    standardTrackingCode,
                    standardDescription,
                    standardWeight,
                    standardDeliveryFee,
                    standardAddress
                );

            Console.WriteLine("\n===== Express Shipment =====");

            Console.Write("Tracking Code: ");
            string expressTrackingCode = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string expressDescription = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            double expressWeight = double.Parse(Console.ReadLine() ?? "0");

            Console.Write("Delivery Fee: ");
            double expressDeliveryFee = double.Parse(Console.ReadLine() ?? "0");

            Console.Write("City: ");
            string expressCity = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string expressStreet = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int expressBuildingNumber =
                int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Extra Fee: ");
            decimal expressExtraFee =
                decimal.Parse(Console.ReadLine() ?? "0");

            DeliveryAddress expressAddress =
                new DeliveryAddress(
                    expressCity,
                    expressStreet,
                    expressBuildingNumber
                );

            ExpressShipment expressShipment =
                new ExpressShipment(
                    expressTrackingCode,
                    expressDescription,
                    expressWeight,
                    expressDeliveryFee,
                    expressAddress,
                    expressExtraFee
                );

            Console.WriteLine("\n===== International Shipment =====");

            Console.Write("Tracking Code: ");
            string internationalTrackingCode = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string internationalDescription = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            double internationalWeight =
                double.Parse(Console.ReadLine() ?? "0");

            Console.Write("Delivery Fee: ");
            double internationalDeliveryFee =
                double.Parse(Console.ReadLine() ?? "0");

            Console.Write("City: ");
            string internationalCity = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string internationalStreet = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int internationalBuildingNumber =
                int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Destination Country: ");
            string destinationCountry = Console.ReadLine() ?? "";

            Console.Write("Customs Fee: ");
            decimal customsFee =
                decimal.Parse(Console.ReadLine() ?? "0");

            DeliveryAddress internationalAddress =
                new DeliveryAddress(
                    internationalCity,
                    internationalStreet,
                    internationalBuildingNumber
                );

            InternationalShipment internationalShipment =
                new InternationalShipment(
                    internationalTrackingCode,
                    internationalDescription,
                    internationalWeight,
                    internationalDeliveryFee,
                    internationalAddress,
                    destinationCountry,
                    customsFee
                );

            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(internationalShipment);

            Console.WriteLine("\n==========================================");
            Console.WriteLine($"       {center.CenterName}");
            Console.WriteLine("==========================================");

            center.PrintAllShipments();

            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine() ?? "";

            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine() ?? "";

            bool removed = center.RemoveShipment(removeCode);

            if (removed)
            {
                Console.WriteLine("Shipment removed successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine("\n==========================================");
            Console.WriteLine("       Remaining Shipments");
            Console.WriteLine("==========================================");

            center.PrintAllShipments();
        }

    }
    }
