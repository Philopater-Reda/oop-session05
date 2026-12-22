using System;
using System.Text;

namespace Assignment05
{
    /* =========================================================================
     * Part 01 - Theoretical Questions
     * =========================================================================
     * Q1 Object Copying
     * a) Assigning one object variable to another copies the reference, not the object.
     * b) No, it does not create a new object; both variables point to the same heap instance.
     * c) Copying a reference duplicates the pointer; copying an object allocates a new instance.
     *
     * Q2 Shallow Copy vs Deep Copy
     * a) Shallow Copy: Creates a new object and copies top-level fields/references.
     * b) Deep Copy: Creates a new object and recursively clones referenced objects.
     * c) Reference-type members in a shallow copy still point to the same objects.
     * d) Reference-type members in a deep copy point to independent cloned objects.
     * e) Deep copy is safer when mutating nested objects must not affect the original.
     *
     * Q3 Static Members
     * a) Static field belongs to the type itself (shared); instance field belongs to each object.
     * b) Static method belongs to the type; it cannot directly access instance members.
     * c) Static constructor initializes static data and runs once before first type use.
     * d) Static class cannot be instantiated and contains only static members.
     *
     * Q4 Extension Methods
     * a) Static methods that add behavior to an existing type without modifying it.
     * b) `this` keyword.
     * c) Inside a non-generic static class.
     * d) No, only accessible members (public/internal as allowed).
     *
     * Q5 Partial Classes and Partial Methods
     * a) A class definition split across multiple declarations/files.
     * b) Organization, code generation, and team collaboration.
     * c) A method declared in one partial part and optionally implemented in another.
     * d) If unimplemented, the compiler removes the declaration and calls to it.
     * ========================================================================= */

    public struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }

    public interface ITrackable
    {
        string GetTrackingStatus();
    }

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }

    public partial class Shipment : ITrackable
    {
        public static int TotalShipmentsCreated;

        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }

        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5m); }
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            trackingCode = string.IsNullOrWhiteSpace(trackingCode) ? "N/A" : trackingCode;
            description = string.IsNullOrWhiteSpace(description) ? "Unknown" : description;
            weight = weight > 0 ? weight : 1m;
            deliveryFee = deliveryFee > 0 ? deliveryFee : 50m;

            this.trackingCode = trackingCode;
            this.description = description;
            this.weight = weight;
            this.deliveryFee = deliveryFee;
            Destination = destination;
            trackingStatus = "Ready";
            TotalShipmentsCreated++;
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
            {
                weight = newWeight;
            }
        }

        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight + extraPackingWeight > 0)
            {
                weight = newWeight + extraPackingWeight;
            }
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public Shipment CopyShipment()
        {
            return DeepCopy();
        }

        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }

        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();
            copy.Destination = new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber);
            return copy;
        }

        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }

    public partial class Shipment
    {
        private string trackingStatus;

        public string GetTrackingStatus()
        {
            return trackingStatus;
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (!string.IsNullOrWhiteSpace(newStatus))
            {
                trackingStatus = newStatus;
                OnTrackingStatusChanged(trackingStatus);
            }
        }

        partial void OnTrackingStatusChanged(string newStatus);
    }

    public class StandardShipment : Shipment, IInsurable
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            base.PrintShipment();
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }

    public class ExpressShipment : Shipment, IInsurable
    {
        public decimal ExtraFee { get; set; }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee >= 0 ? extraFee : 0m;
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5m) + ExtraFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }

    public class InternationalShipment : Shipment, IInsurable
    {
        public string DestinationCountry { get; set; }
        public decimal CustomsFee { get; set; }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee >= 0 ? customsFee : 0m;
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5m) + CustomsFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code      : {TrackingCode}");
            Console.WriteLine($"Description        : {Description}");
            Console.WriteLine($"Weight             : {Weight} KG");
            Console.WriteLine($"Delivery Fee       : {DeliveryFee} EGP");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee        : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost     : {EstimatedCost} EGP");
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
    }

    public static class DeliveryUtilities
    {
        public static void PrintSeparator()
        {
            Console.WriteLine("==========================================");
        }

        public static void PrintSystemTitle()
        {
            PrintSeparator();
            Console.WriteLine("Smart Delivery Management System");
            PrintSeparator();
        }
    }

    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            string type = shipment switch
            {
                StandardShipment => "Standard",
                ExpressShipment => "Express",
                InternationalShipment => "International",
                _ => "Shipment"
            };

            return $"{shipment.TrackingCode} | {type} | {shipment.Weight} KG | {shipment.GetTrackingStatus()}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            return string.Equals(shipment.GetTrackingStatus(), "Delivered", StringComparison.OrdinalIgnoreCase);
        }
    }

    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"{shipment.CalculateInsurance():0.00} EGP");
        }
    }

    public class DeliveryCenter
    {
        private readonly Shipment[] shipments = new Shipment[20];
        private int count;

        public string CenterName { get; set; }

        public Shipment this[int index]
        {
            get => (index >= 0 && index < count) ? shipments[index] : null;
            set { if (index >= 0 && index < count) shipments[index] = value; }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (count >= shipments.Length) return false;
            shipments[count++] = shipment;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < count - 1; j++) shipments[j] = shipments[j + 1];
                    shipments[--count] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Delivery Center");
            DeliveryUtilities.PrintSeparator();
            for (int i = 0; i < count; i++)
            {
                shipments[i].PrintShipment();
            }
        }

        public void PrintTrackingStatuses()
        {
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(shipments[i].GetTrackingStatus());
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            DeliveryUtilities.PrintSystemTitle();

            Console.WriteLine("Creating Shipments..");
            StandardShipment s1 = new StandardShipment("SH001", "Laptop", 3m, 80m, new DeliveryAddress("Cairo", "Tahrir", 15));
            Console.WriteLine("Standard Shipment Created");

            ExpressShipment s2 = new ExpressShipment("SH002", "Mobile Phone", 2m, 60m, new DeliveryAddress("Cairo", "Nasr City", 10), 30m);
            Console.WriteLine("Express Shipment Created");

            InternationalShipment s3 = new InternationalShipment("SH003", "Television", 8m, 120m, new DeliveryAddress("Berlin", "Alexanderplatz", 5), "Germany", 100m);
            Console.WriteLine("International Shipment Created");

            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");

            // Reference assignment
            Console.WriteLine("Object Copying");
            Shipment shipment2 = s1;
            Console.WriteLine($"Original Shipment : {s1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {shipment2.TrackingCode}");
            Console.WriteLine($"Same Object: {ReferenceEquals(s1, shipment2)}");

            // Shallow Copy
            Console.WriteLine("Shallow Copy");
            Shipment shallow = s1.ShallowCopy();
            Console.WriteLine($"Original Shipment Address: {s1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {shallow.Destination.City}");
            Console.WriteLine("Changing copied shipment address...");
            DeliveryAddress shallowAddr = shallow.Destination;
            shallowAddr.City = "Giza";
            shallow.Destination = shallowAddr;
            Console.WriteLine($"Original Shipment Address: {s1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {shallow.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object: {ReferenceEquals(s1.Destination, shallow.Destination)}");

            s1.Destination = new DeliveryAddress("Cairo", "Tahrir", 15);

            // Deep Copy
            Console.WriteLine("Deep Copy");
            Shipment deep = s1.DeepCopy();
            Console.WriteLine($"Original Shipment Address: {s1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {deep.Destination.City}");
            Console.WriteLine("Changing copied shipment address...");
            deep.Destination = new DeliveryAddress("Giza", "Haram", 20);
            Console.WriteLine($"Original Shipment Address: {s1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {deep.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object: {ReferenceEquals(s1.Destination, deep.Destination)}");

            // Extension Methods
            s1.UpdateTrackingStatus("In Transit");
            s2.UpdateTrackingStatus("Out For Delivery");
            s3.UpdateTrackingStatus("Delivered");

            Console.WriteLine("Extension Methods");
            Console.WriteLine(s1.GetSummary());
            Console.WriteLine(s2.GetSummary());
            Console.WriteLine(s3.GetSummary());
            Console.WriteLine($"SH001 Is Delivered: {s1.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered: {s3.IsDelivered()}");

            // Assignment 04 functionality inside DeliveryCenter
            DeliveryCenter center = new DeliveryCenter { CenterName = "Cairo Center" };
            center.AddShipment(s1);
            center.AddShipment(s2);
            center.AddShipment(s3);
            center.PrintAllShipments();

            Console.WriteLine("Tracking Status");
            center.PrintTrackingStatuses();

            ITrackable[] trackables = { s1, s2, s3 };
            foreach (ITrackable t in trackables)
            {
                DeliveryReport.PrintShipment(t);
            }

            IInsurable[] insurables = { s1, s2, s3 };
            foreach (IInsurable ins in insurables)
            {
                DeliveryReport.PrintInsurance(ins);
            }

            // Static Utilities
            Console.WriteLine("Static Utilities");
            Console.WriteLine("Delivery Center");
            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");

            // Partial Method demonstration
            Console.WriteLine("Partial Method");
            s3.UpdateTrackingStatus("Delivered");

            Console.WriteLine("Assignment Completed");
        }
    }
}