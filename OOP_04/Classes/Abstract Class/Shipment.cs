using OOP_04.Struct;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_04.Classes
{
    internal abstract class Shipment
    {
        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;


        #region Constructors
        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = default;
        }

        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            this.Destination = destination;
        }
        #endregion


        #region Properties

        public abstract decimal EstimatedCost { get;  }
        public DeliveryAddress Destination { get; set; }

        public string TrackingCode { get;  }
        public string? Description
        {
            get { return description; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    Console.WriteLine("Invalid Destination");
                else
                    description = value;
            }
        }

        public double Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        //public virtual decimal EstimatedCost
        //{
        //    get
        //    {
        //        return (DeliveryFee + ((decimal)Weight * 5));
        //    }
        //}

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }
        #endregion


        #region Methods
        public void updateWeight(double weight)
        {

            Weight = weight;
            Console.WriteLine($"-->Updated Weight without Packing : {Weight} KG");

        }

        public void updateWeight(double weight, double extraPacking)
        {

            Weight = weight + extraPacking;

            Console.WriteLine($"-->Updated Weight After Packing : {Weight} KG");

        }

        public abstract void PrintShipment();

        
        #endregion
    }
}
