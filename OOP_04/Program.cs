using OOP_04.Classes;
using OOP_04.Classes.Inheritance;
using OOP_04.Classes.Interface;
using OOP_04.Struct;

namespace OOP_04
{
    internal class Program
    {
        #region question01
        /*
         
         a) Is a process of hidding implementation details and show important features
         
         b)It is one of the four pillars of OOP because it reduces complexity , Enhance security and
           improves maitainability

         */
        #endregion


        #region Quetion02
        /*
         
         a) Abstract class is a partial blueprint for related classes , while an interface is a contract defining behaviors 
               that any class can implement .
         
         b) when i want class to support multiple inheritance since it can implement many interfaces.
         
         c) class cannot inherit multiple abstract classes | yes, class can implement multiple interfaces
         
         */
        #endregion


        static void Main(string[] args)
        {

            Driver driver1 = new Driver();
            DeliveryCenter deliveryCenter = new DeliveryCenter();
            deliveryCenter.driver = driver1;

            StandardShipment? standard = null;
            InternationalShipment? international = null;
            ExpressShipment? expressShipment = null;


            Console.WriteLine("==========================================");
            while (true)
            {
                Console.Write("Enter Delivery Center Name: ");
                deliveryCenter.CenterName = Console.ReadLine()!;
                if (!string.IsNullOrEmpty(deliveryCenter.CenterName))
                    break;

            }
            Console.WriteLine("==========================================");

            while (true)
            {
                Console.Write("Driver Name: ");
                deliveryCenter.driver.FullName = Console.ReadLine()!;
                if (!string.IsNullOrEmpty(deliveryCenter.driver.FullName))
                    break;
            }
            Console.WriteLine("--------------------------------------------");


            string[] ShipmentTypes = { "Standard Shipment", "Express Shipment", "International Shipment" };

            for (int i = 0; i < 3; i++)
            {

                Console.WriteLine($"\n--- {ShipmentTypes[i]} ---\n");

                string trackCode;
                while (true)
                {
                    Console.Write("Tracking Code: ");
                    trackCode = Console.ReadLine()!;
                    if (!string.IsNullOrWhiteSpace(trackCode))
                        break;
                    Console.WriteLine("Invalid Tracking Code !");
                }

                string description;
                while (true)
                {
                    Console.Write("Description: ");
                    description = Console.ReadLine()!;
                    if (!string.IsNullOrWhiteSpace(description))
                        break;
                    Console.WriteLine("Invalid Description");
                }

                decimal weight;
                while (true)
                {
                    Console.Write("Weight: ");
                    if (decimal.TryParse(Console.ReadLine(), out weight) && weight > 0)
                        break;
                    Console.WriteLine("Invalid Weight");
                }

                decimal deliveryFee;
                while (true)
                {
                    Console.Write("Delivery Fee: ");
                    if (decimal.TryParse(Console.ReadLine(), out deliveryFee) && deliveryFee > 0)
                        break;
                    Console.WriteLine("Invalid DeliveryFee");
                }

                DeliveryAddress deliveryAddress = new DeliveryAddress();

                if (i == 0)
                {
                    standard = new StandardShipment(trackCode, description, weight, deliveryFee, deliveryAddress);
                    deliveryCenter.AddShipment(standard);
                    Console.WriteLine("-----------------------------------------------------");
                }
                else if (i == 1)
                {
                    decimal extraFee;
                    while (true)
                    {
                        Console.Write("Extra Fee: ");
                        if (decimal.TryParse(Console.ReadLine(), out extraFee) && extraFee > 0)
                            break;
                        Console.WriteLine("Invalid ExtraFee");
                    }

                     expressShipment = new ExpressShipment(trackCode, description, weight, deliveryFee, deliveryAddress, extraFee);
                    deliveryCenter.AddShipment(expressShipment);
                    Console.WriteLine("-----------------------------------------------------");
                }
                else
                {
                    string destinationCountry;
                    while (true)
                    {
                        Console.Write("Destination Country: ");
                        destinationCountry = Console.ReadLine()!;
                        if (!string.IsNullOrWhiteSpace(destinationCountry))
                            break;
                        Console.WriteLine("Invalid Destination Country");
                    }

                    decimal customFee;
                    while (true)
                    {
                        Console.Write("Custom Fee: ");
                        if (decimal.TryParse(Console.ReadLine(), out customFee) && customFee > 0)
                            break;
                        Console.WriteLine("Invalid CustomFee");
                    }

                    international = new InternationalShipment(trackCode, description, weight, deliveryFee, deliveryAddress, destinationCountry,
                        customFee);
                    deliveryCenter.AddShipment(international);
                    Console.WriteLine("========================================================");
                }
            }


            #region Print All Shipments

            Console.WriteLine("\t __All Shipments__");
            deliveryCenter.PrintAllShipments();

            #endregion

            //print tracking status
            deliveryCenter.PrintTrackingStatuses();


            Console.WriteLine("\n==========================================\n");

           
            deliveryCenter.PrintInsurance();


            Console.WriteLine("\n==========================================\n");


            ITrackable[] trackables =
            {
             standard,international,expressShipment

            };
            foreach (ITrackable trackable in trackables)
                Console.WriteLine(trackable.GetTrackingStatus());


            Console.WriteLine("\n==========================================\n");


            IInsurable[] insurables =
           {
             standard,expressShipment,international

           };
            foreach (IInsurable insurable  in insurables)
                Console.WriteLine($"-{insurable.GetType().Name} insurance: {insurable.CalculateInsurance()} EGP");

        }
    }
}
