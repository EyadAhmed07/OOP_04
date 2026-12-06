
using OOP_04.Struct;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_04.Classes.Inheritance
{
    internal class In_PriorityInternationalShipment:InternationalShipment
    {
        public In_PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination,
            string destinationCountry, decimal customsFee) : base(trackingCode, description, weight, deliveryFee,destination,destinationCountry, customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("In In_PriorityInternationalShipment Class ");
        }
    }
}
