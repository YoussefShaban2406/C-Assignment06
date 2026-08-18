using System;
using System.Collections.Generic;
using System.Text;

namespace C_Assignment06
{
    public class Shipment
    {
            private string TrackingCode;
            private string Description;
            private double Weight;
            private double DeliveryFee;

            public Shipment(string trackingCode, string description, double weight, double deliveryFee, DeliveryAddress destination)
            {
                TrackingCode = "";
                Description = "";
                Weight = 0;
                DeliveryFee = 0;
                Destination = destination;

                this.TrackingCode = trackingCode;
                this.Description = description;
                this.Weight = weight;
                this.DeliveryFee = deliveryFee;
            }

            public Shipment(string trackingCode)
            {
                TrackingCode = "";
                Description = "Unknown";
                Weight = 1;
                DeliveryFee = 50;

                Destination = new DeliveryAddress(
                    "Unknown",
                    "Unknown",
                    0
                );

                TrackingCode = trackingCode;

                if (string.IsNullOrWhiteSpace(TrackingCode))
                {
                    TrackingCode = "Unknown";
                }
            }

        public Shipment(string trackingCode,string description,double weight,double deliveryFee,string city,string street,int buildingNumber)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;

            Destination = new DeliveryAddress(city,street,buildingNumber);
        }


        public string TrackingCodeProperty
            {
                get { return TrackingCode; }
                private set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        TrackingCode = value;
                }
            }

            public string DescriptionProperty
            {
                get { return Description; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        Description = value;
                }
            }

            public double WeightProperty
            {
                get { return Weight; }
                set
                {
                    if (value > 0)
                        Weight = value;
                }
            }

            public double DeliveryFeeProperty
            {
                get { return DeliveryFee; }
                private set
                {
                    if (value > 0)
                        DeliveryFee = value;
                }
            }

            public DeliveryAddress Destination { get; set; }

            public virtual double EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5); }
            }

            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                {
                    DeliveryFee = (double)newFee;
                }
            }

            public virtual void PrintShipment()
            {
                Console.WriteLine("----- Shipment Information -----");
                Console.WriteLine($"Tracking Code : {TrackingCode}");
                Console.WriteLine($"Description   : {Description}");
                Console.WriteLine($"Weight        : {Weight}");
                Console.WriteLine($"Delivery Fee  : {DeliveryFee}");
                Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
                Console.WriteLine($"Estimated Cost: {EstimatedCost}");
                Console.WriteLine("--------------------------------");
            }

        public void UpdateWeight(double newWeight)
        {
            if (newWeight > 0)
            {
                WeightProperty = newWeight;
            }
        }

        public void UpdateWeight(double newWeight, double extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight >= 0)
            {
                WeightProperty = newWeight + extraPackingWeight;
            }
        }

    }
    }
