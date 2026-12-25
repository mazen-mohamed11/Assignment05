using System;

namespace Assignment05
{
    class Program
    {
        static void Main(string[] args)
        {
            #region
            //Q1 (a)
            // the result of the copy one will change but the original variable will be the same not change because struct is a value type so when the value change the result will change in the copy variable only.

            //Q1 (b)
            // the result of the copy one will be the same because class is a reference type so when you change one the other will change because both of them refer to the same object in memory.
            #endregion
            #region
            //Q2 (a)
            // 1 - public fields => anyone can directly access and modify the fields so the fields must be private.
            // 2 - no validation => wrong values can be assigned.
            // 3 - no control over data modification => the class cannot control when and how its data is changed.

            //Q2 (b)
            // 1 - data protection => private fields prevent direct access from outside the class.
            // 2 - validation => public properties allow validation before assign any values.
            // 3 - controlling => properties control how data is read and set and modify.
            // 4 - maintainability => any modification internal class can change or modify without affecting external code that use the properties.
            #endregion
            #region
            // part 02
            // Q1
            DeliveryAddress address01 = new DeliveryAddress("Alex", "smouha", 15);
            DeliveryAddress address02 = address01;
            address02.City = "cairo";
            address02.Street = "maadi";
            address02.BuildingNumber = 17;
            Console.WriteLine($"the original address => {address01.GetFullAddress()}");
            Console.WriteLine($"the copied address => {address02.GetFullAddress()}");
            #endregion
            // part02(point 6)
            // a
            DeliveryCenter center01 = new DeliveryCenter();
            // b
            for(int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter data for shipment {i + 1}");
                Console.Write("Tracking Code : ");
                string trackingCode =  Console.ReadLine();
                Console.Write("Description : ");
                string description = Console.ReadLine();
                Console.Write("Weight : ");
                double weight = Convert.ToDouble(Console.ReadLine());
                Console.Write("DeliveryFee : ");
                decimal deliveryFee = Convert.ToDecimal(Console.ReadLine());
                Console.Write("City : ");
                string city = Console.ReadLine();
                Console.Write("Street : ");
                string street = Console.ReadLine();
                Console.Write("Building Number : ");
                int buildingNumber = Convert.ToInt32(Console.ReadLine());

                DeliveryAddress address03 = new DeliveryAddress(city, street, buildingNumber);
                Shipment shipment = new Shipment(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    address03
                    );

                bool isAdded = center01.AddShipment(shipment);
                if (isAdded)
                {
                    Console.WriteLine("Shipment added successfully.");
                }
                else
                    Console.WriteLine("The Center is Full");
            }

            Console.WriteLine("All Shipments : ");
            for(int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Shipment {i + 1}");
                Shipment shipment = center01[i];

                if (shipment != null)
                {
                    shipment.PrintShipment();
                }
            }

            Console.WriteLine("Enter Your TrackingCode : ");
            string trackingCode01 = Console.ReadLine();

            Shipment search = center01[trackingCode01];
            if (search != null)
            {
                search.PrintShipment();
            }
            else
                Console.WriteLine("Your Shipment is not found");
        }
    }
}