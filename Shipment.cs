using System;
using System.Collections.Generic;
using System.Text;

using System;

namespace SmartDeliveryManagementSystem
{
    public class Shipment : ITrackable
    {
        public static int TotalShipmentsCreated;
        private string trackingStatus;

        public string TrackingCode { get; set; }
        public string ShipmentType { get; set; }
        public double Weight { get; set; }
        public DeliveryAddress Address { get; set; }

        public virtual double EstimatedCost => Weight * 10;

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public Shipment(string trackingCode, double weight, DeliveryAddress address, string trackingStatus = "In Transit")
        {
            TrackingCode = trackingCode;
            Weight = weight;
            Address = address;
            this.trackingStatus = trackingStatus;
            TotalShipmentsCreated++;
        }

        public Shipment(string trackingCode, string shipmentType, double weight, DeliveryAddress address, string trackingStatus = "In Transit")
            : this(trackingCode, weight, address, trackingStatus)
        {
            ShipmentType = shipmentType;
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        public string GetTrackingStatus()
        {
            return trackingStatus;
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            trackingStatus = newStatus;
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"{TrackingCode} | {ShipmentType} | {Weight} KG | {Address?.City} | {GetTrackingStatus()} | Cost: {EstimatedCost}");
        }

        public Shipment CopyShipment()
        {
            return (Shipment)this.MemberwiseClone();
        }

        public Shipment ShallowCopy()
        {
            return (Shipment)this.MemberwiseClone();
        }

        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)this.MemberwiseClone();
            if (this.Address != null)
            {
                copy.Address = new DeliveryAddress(this.Address.Street, this.Address.City, this.Address.Country);
            }
            return copy;
        }
    }

    public class StandardShipment : Shipment
    {
        public override double EstimatedCost => Weight * 10;

        public StandardShipment(string trackingCode, double weight, DeliveryAddress address, string trackingStatus = "In Transit")
            : base(trackingCode, "Standard", weight, address, trackingStatus)
        {
            Console.WriteLine("Standard Shipment Created");
        }
    }

    public class ExpressShipment : Shipment
    {
        public override double EstimatedCost => (Weight * 15) + 20;

        public ExpressShipment(string trackingCode, double weight, DeliveryAddress address, string trackingStatus = "In Transit")
            : base(trackingCode, "Express", weight, address, trackingStatus)
        {
            Console.WriteLine("Express Shipment Created");
        }
    }

    public class InternationalShipment : Shipment
    {
        public override double EstimatedCost => (Weight * 25) + 50;

        public InternationalShipment(string trackingCode, double weight, DeliveryAddress address, string trackingStatus = "In Transit")
            : base(trackingCode, "International", weight, address, trackingStatus)
        {
            Console.WriteLine("International Shipment Created");
        }
    }
}