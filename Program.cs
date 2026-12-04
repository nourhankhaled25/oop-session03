namespace assignment_07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // therotical questions
            #region Q 01 
            /* a:
             method overloading : when we have multiple methods with the same name but different parameters
             method overriding : when we have a method in the parent class and we want to change its behavior in the derived class
             b:
             static binding : resolved at compile time, the reference type decides which method to call
             dynamic binding : resolved at runtime, the object type decides which method to call 
            */
            #endregion

            #region Q 02 
            /* a- prevent inhertance from that class 
             b- sealed class cannot be inherited, while sealed method cannot be overridden
             c- No, it cannot be overridden because sealed keyword explicitly stops overriding in derived classes
            */
            #endregion

            #region run the program 

            Driver driverr = new Driver(1, "John Doe", "1234567890");
            DeliveryCenter deliveryCenter = new DeliveryCenter("Main Center");
            deliveryCenter.driver = driverr;
            
            Shipment standardShipment = new StandardShipment("STD123", "Standard Package", 2.5m, 50m, new DeliveryAddress("123 Main St", "Cairo", 10));
            Shipment expressShipment = new ExpressShipment("EXP456", "Express Package", 1.5m, 100m, new DeliveryAddress("456 Oak Ave", "Alexandria", 20), 10m);
            Shipment internationalShipment = new InternationalShipment("INT789", "International Package", 3.0m, 150m, new DeliveryAddress("789 Elm St", "Giza", 30), "USA", 20m);
            deliveryCenter.AddShipment(standardShipment);
            deliveryCenter.AddShipment(expressShipment);
            deliveryCenter.AddShipment(internationalShipment);

            Console.WriteLine("Main Center");
            Console.WriteLine("---------------------------------------");
            Console.WriteLine($"Driver: {driverr.FullName}");
            Console.WriteLine("---------------------------------------");

            deliveryCenter.PrintAllShipments();
            Console.WriteLine("---------------------------------------");

            DeliveryHelper.PrintShipmentDetails(standardShipment);
            Console.WriteLine("---------------------------------------");
            DeliveryHelper.PrintShipmentDetails(expressShipment);
            Console.WriteLine("---------------------------------------");
            DeliveryHelper.PrintShipmentDetails(internationalShipment);
            Console.WriteLine("---------------------------------------");

            Console.WriteLine("Updating Weight:");
            Console.WriteLine("---------------------------------------");
            Console.WriteLine( $"Current Weight :{standardShipment.Weight} KG");
            decimal updatedWeight = standardShipment.WeightUpdated(3.0m);
            Console.WriteLine( $"Updated Weight :{updatedWeight} KG");
            decimal updatedWeight02 = standardShipment.WeightUpdated(6);
            Console.WriteLine( $"Updated Weight After Packing :{updatedWeight02} KG");

            Shipment[] shipss = 
            {
                new StandardShipment("STD123", "Standard Package", 2.5m, 50m, new DeliveryAddress("123 Main St", "Cairo", 10)),
                new ExpressShipment("EXP456", "Express Package", 1.5m, 100m, new DeliveryAddress("456 Oak Ave", "Alexandria", 20), 10m),
                new InternationalShipment("INT789", "International Package", 3.0m, 150m, new DeliveryAddress("789 Elm St", "Giza", 30), "USA", 20m)
            };
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("Printing Using Shipment[]... ");
            Console.WriteLine();
            foreach (Shipment shipment in shipss)
            {
                shipment.PrintShipment();
                Console.WriteLine("---------------------------------------");
            }

            //this class cannot be inherited because it is sealed
            CompletedShipment comClas = new CompletedShipment("COM123", "Completed Package", 2.0m, 75m, new DeliveryAddress("321 Maple St", "Cairo", 15));
            Console.WriteLine("Test sealed class");
            Console.WriteLine();
            comClas.PrintShipment();
            Console.WriteLine("---------------------------------------");
            //if there is subclass from PriorityInternationalShipment it cannot override this 'GenerateCustomsReport' method because it's sealed
            PriorityInternationalShipment sealMthod = new PriorityInternationalShipment("PRI456", "Priority International Package", 4.0m, 200m, new DeliveryAddress("654 Pine St", "Alexandria", 25), "UK", 30m);
            Console.WriteLine("Test sealed method");
            Console.WriteLine();
            sealMthod.GenerateCustomsReport();
            #endregion
        }
    }
    #region DeliveryAddress struct
    public struct DeliveryAddress

    {
        private string street;
        private string city;
        private int BuildingNumber;
        public DeliveryAddress(string street, string city, int buildingNumber)
        {
            this.street = street;
            this.city = city;
            this.BuildingNumber = buildingNumber;
        }
        public string GetFullAddress()
        {
            return $"{street}, {city}, {BuildingNumber}";
        }


    }
    #endregion

    #region Shipment class
    public class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;

        #region Properties
        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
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

        public DeliveryAddress Destination
        {
            get { return destination; }
            set { destination = value; }
        }

        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }
        #endregion

        #region Constructors
        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }
        #endregion

        #region Methods
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public virtual void PrintShipment()
        {
           
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public decimal WeightUpdated(decimal newWeight)
        {
            if (newWeight > 0)
            {
                Weight = newWeight;
            }
            return Weight;
        }

        public decimal WeightUpdated(int extraPacking)
        {
            if (extraPacking > 0)
            {
                Weight += extraPacking;
            }
            return Weight;
        }
        #endregion
    }

    #endregion

    #region DeliveryCenter class
    public class DeliveryCenter
    {
        private string centerName;
        private Shipment[] shipments;
        public Driver driver { get; set; }

        public DeliveryCenter(string CenterName)
        {
            centerName = CenterName;
            shipments = new Shipment[20];
        }

        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= shipments.Length)
                    return default;

                return shipments[index];
            }
            set
            {
                if (index < 0 || index >= shipments.Length)
                    return;

                shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                foreach (Shipment shipment in shipments)
                {
                    if (shipment != null && shipment.TrackingCode == trackingCode)
                        return shipment;
                }
                return default;
            }
        }

        public bool AddShipment(Shipment ship)
        {
            if (ship == null)
                return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = ship;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    Console.WriteLine("-----------------------------");
                }
            }
        }
    }
    #endregion

    #region StandardShipment class
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
              : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment ");
            Console.WriteLine("");
            base.PrintShipment();
        }
    }
    #endregion

    #region ExpressShipment class

    public class ExpressShipment : Shipment
    {
        private decimal ExtraFee;
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public decimal extraFee
        {
            set
            {
                if (ExtraFee <= 0)

                    ExtraFee = value;
            }
            get { return ExtraFee; }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine();
            base.PrintShipment();
            Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
        }
    }
    #endregion

    #region InternationalShipment class

    public class InternationalShipment : Shipment
    {
        private string DestinationCountry;
        private decimal CustomsFee;
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
           : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        public string destinationCountry
        {
            private set { if (!string.IsNullOrWhiteSpace(value)) DestinationCountry = value; }

            get { return DestinationCountry; }
        }
        public decimal customsFee
        {
            set
            {
                if (CustomsFee <= 0)

                    CustomsFee = value;
            }
            get { return CustomsFee; }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine();
            base.PrintShipment();
            Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report for {TrackingCode} - Country: {DestinationCountry}");
        }
}
    #endregion

    #region Driver class
    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }

    #endregion

    #region CompletedShipment class

    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
    }

    #endregion

    #region PriorityInternationalShipment class
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            base.GenerateCustomsReport();
            Console.WriteLine("Priority shipment applied successfully.");
        }
    }
    #endregion

    #region DeliveryHelper class
     public static class DeliveryHelper
    {
       public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
        }
    }
    #endregion
}