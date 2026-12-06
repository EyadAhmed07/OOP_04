
//using OOP_3.Classes;
using OOP_04.Classes;
using OOP_04.Classes.Interface;
using OOP_04.Struct;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_04.Classes.Inheritance
{
    internal class StandardShipment:Shipment,ITrackable, IInsurable
    {
        public StandardShipment(string trackingcode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) 
            :base(trackingcode, description, weight, deliveryFee, destination)
        {

        }

        public override decimal EstimatedCost => (DeliveryFee + ((decimal)Weight * 5));



        #region Methods
        public decimal CalculateInsurance()
        {
            return 0.05m * EstimatedCost;
        }

        public string GetTrackingStatus()
        {
            return ($"Shipment {TrackingCode} is Ready.");
        }

        public override void PrintShipment()
        {
            Console.WriteLine("     *Standard Shipment*");
            Console.WriteLine($"Tracking Code    : {TrackingCode}");
            Console.WriteLine($"Description      : {Description}");
            Console.WriteLine($"Weight           : {Weight}");
            Console.WriteLine($"Delivery Fee     : {DeliveryFee}");
            //Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost   : {EstimatedCost}");
        } 
        #endregion
    }
}
