using OOP_04.Classes;
using OOP_04.Struct;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_04.Classes.Inheritance
{
    internal sealed class CompletedShipmen:Shipment
    {
        public CompletedShipmen(string trackingcode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingcode, description, weight, deliveryFee, destination)
        {

        }

        public override decimal EstimatedCost => throw new NotImplementedException();

        public override void PrintShipment()
        {
            throw new NotImplementedException();
        }
    }
}
