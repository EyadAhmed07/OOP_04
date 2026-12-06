using OOP_04.Classes.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_04.Classes
{
    internal class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine( shipment.GetTrackingStatus());
        }

        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"{shipment.GetType().Name} Insurance: {shipment.CalculateInsurance()} EGP");
        }
    }
}
