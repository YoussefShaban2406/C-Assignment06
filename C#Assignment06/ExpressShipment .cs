using System;
using System.Collections.Generic;
using System.Text;

namespace C_Assignment06
{
    public class ExpressShipment : Shipment
    {
        public ExpressShipment(string trackingCode,string description,double weight,double deliveryFee,string city,string street,int buildingNumber,decimal extraFee): base(
        trackingCode,
        description,
        weight,
        deliveryFee,
        city,
        street,
        buildingNumber)
        {
            ExtraFee = extraFee;
        }

        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                {
                    extraFee = value;
                }
            }
        }

        public override double EstimatedCost
        {
            get
            {
                return DeliveryFeeProperty + (WeightProperty * 5) + (double)ExtraFee;
            }
        }

        public ExpressShipment(
            string trackingCode,
            string description,
            double weight,
            double deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Extra Fee     : {ExtraFee}");
        }
    }
}
