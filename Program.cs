using System.Numerics;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RouteAssignment2
{
    public interface ITrackable
    {
        string GetTrackingStatus();
    }

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 1

            #region Q1
            //A)

            //Abstraction means showing only what an object does and hiding how it does it.
            //The base type says what must exist, such as EstimatedCost, and each child decides how to implement it.
            #endregion

            #region b)
            //It reduces complexity, because the caller only sees a simple contract.
            //It enforces a common design: every child must implement the required members.
            #endregion

            #region Question 2

            #region
            //A)
            //An abstract class is a shared base for related classes("is-a"). It can have fields, constructors and implemented members alongside abstract ones
            //An interface is a contract of capabilities("can-do") with no fields or constructors, and its members are abstract and public by default.
            #endregion

            #region b)
            //Use an interface when unrelated classes need the same capability, when a class needs several capabilities, or when you only want a contract with no shared state or code.
            //Use an abstract class when the types are closely related and share code or fields.
            #endregion

        #region c)
            //A class cannot inherit from multiple abstract classes,
            //because C# allows only single class inheritance. It can implement multiple interfaces.
        #endregion

            #endregion
            #endregion


            Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");
        DeliveryCenter center = new DeliveryCenter("Cairo Delivery Center");
        center.Driver = driver;


        StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80,
            new DeliveryAddress("Cairo", "Taha Hussein", 3));
        ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60,
            new DeliveryAddress("Giza", "Pyramids St", 12), 30);
        InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120,
            new DeliveryAddress("Alexandria", "Corniche", 7), 100, "Germany");


        center.AddShipment(standard);
        center.AddShipment(express);
        center.AddShipment(international);
        center.PrintAllShipments();

        center.PrintTrackingStatuses();


        Console.WriteLine("Insurance");
        DeliveryReport.PrintInsurance(standard);
        DeliveryReport.PrintInsurance(express);
        DeliveryReport.PrintInsurance(international);
        Console.WriteLine("==========================================");

        Console.WriteLine("Printing Using ITrackable[]...");
        ITrackable[] trackables = { standard, express, international };
        foreach (ITrackable t in trackables)
        {
            DeliveryReport.PrintShipment(t);
        }

        Console.WriteLine("Printing Using IInsurable[]...");
        IInsurable[] insurables = { standard, express, international };
        foreach (IInsurable i in insurables)
        {
            DeliveryReport.PrintInsurance(i);
        }
        Console.WriteLine("==========================================");
        Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
        Console.WriteLine();

        Console.WriteLine("Printing Using DeliveryHelper...");
        DeliveryHelper.PrintShipmentDetails(standard);
        DeliveryHelper.PrintShipmentDetails(express);
        DeliveryHelper.PrintShipmentDetails(international);

        Console.WriteLine("Updating Weight...\n");
        Console.WriteLine($"Original Weight : {standard.weight} KG");
        standard.UpdateWeight(5);
        Console.WriteLine($"Updated Weight : {standard.weight} KG");
        standard.UpdateWeight(5, 0.5m);
        Console.WriteLine($"Updated Weight After Packing : {standard.weight} KG");

        Console.WriteLine("Printing Using Shipment[]...");
        Shipment[] shipments = { standard, express, international };
        foreach (Shipment s in shipments)
        {
            s.PrintShipment();
        }

        Console.WriteLine("Sealed Class / Sealed Method Demo...");
        CompletedShipment completed = new CompletedShipment("SH004", "Keyboard", 1, 40,
            new DeliveryAddress("Cairo", "Nasr City", 5));
        completed.PrintShipment();

        PriorityInternationalShipment priority = new PriorityInternationalShipment("SH005", "Camera", 2, 150,
            new DeliveryAddress("Cairo", "Zamalek", 9), 60, "France");
        Console.WriteLine(priority.GenerateCustomsReport());
            }

            public struct DeliveryAddress
            {
                public string City;
                public string Street;
                public int BuildingNumber;
                public DeliveryAddress(string City, string Street, int BuildingNumber)
                {
                    this.City = City;
                    this.Street = Street;
                    this.BuildingNumber = BuildingNumber;
                }
                public string GetFullAddress()
                {
                    return $"{City},{Street},{BuildingNumber}";
                }
            }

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


            public abstract class Shipment : ITrackable, IInsurable
            {
                private string TrackingCode = "UNKNOWN";
                private string Description = "Unknown";
                protected decimal Weight = 1;
                protected decimal DeliveryFee = 50;
                private DeliveryAddress Destination;

                public string trackingCode
                {
                    get { return TrackingCode; }
                    init
                    {
                        if (!string.IsNullOrWhiteSpace(value))
                        {
                            TrackingCode = value;
                        }
                    }
                }
                public string description
                {
                    get { return Description; }
                    set
                    {
                        if (!string.IsNullOrWhiteSpace(value))
                            Description = value;
                    }
                }
                public decimal weight
                {
                    get { return Weight; }
                    set
                    {
                        if (value > 0)
                        {
                            Weight = value;
                        }
                    }
                }
                public decimal deliveryFee
                {
                    get { return DeliveryFee; }
                    private set
                    {
                        if (value > 0)
                        {
                            DeliveryFee = value;
                        }
                    }
                }
                public DeliveryAddress destination
                {
                    get { return Destination; }
                    set { Destination = value; }
                }

                public abstract decimal EstimatedCost { get; }
                public abstract void PrintShipment();

                public abstract string GetTrackingStatus();
                public abstract decimal CalculateInsurance();

                public virtual string Title
                {
                    get { return "Shipment"; }
                }

                protected Shipment(string TrackingCode)
                {
                    this.trackingCode = TrackingCode;
                    Description = "Unknown";
                    Weight = 1;
                    DeliveryFee = 50;
                    Destination = new DeliveryAddress("Cairo", "Taha Hussein", 3);
                }
                protected Shipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination)
                {
               
                    this.trackingCode = TrackingCode;
                    this.description = Description;
                    this.weight = Weight;
                    this.deliveryFee = DeliveryFee;
                    this.Destination = Destination;
                }
                public void UpdateDeliveryFee(decimal newFee)
                {
                    if (newFee > 0)
                    {
                        DeliveryFee = newFee;
                    }
                }

                public void UpdateWeight(decimal newWeight)
                {
                    if (newWeight > 0)
                    {
                        Weight = newWeight;
                    }
                }
                public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
                {
                    if (newWeight > 0 && extraPackingWeight >= 0)
                    {
                        Weight = newWeight + extraPackingWeight;
                    }
                }

                protected string BasicInfo()
                {
                    return $"{Title}\nTracking Code : {TrackingCode}\nDescription : {Description}\n" +
                           $"Weight : {Weight} KG\nDelivery Fee : {DeliveryFee} EGP";
                }
                protected string CostLine()
                {
                    return $"Estimated Cost : {EstimatedCost} EGP";
                }
            }

            public class StandardShipment : Shipment
            {
                public StandardShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination) :
                    base(TrackingCode, Description, Weight, DeliveryFee, Destination)
                {
                }

                public override string Title
                {
                    get { return "Standard Shipment"; }
                }
                public override decimal EstimatedCost
                {
                    get { return DeliveryFee + (Weight * 5); }
                }
                public override void PrintShipment()
                {
                    Console.WriteLine(BasicInfo() + "\n" + CostLine());
                }
                public override string GetTrackingStatus()
                {
                    return $"Shipment {trackingCode} is Ready.";
                }
                public override decimal CalculateInsurance()
                {
                    return EstimatedCost * 0.05m;
                }
            }

            public class ExpressShipment : Shipment
            {
                private decimal ExtraFee;
                public ExpressShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination, decimal ExtraFee) :
                    base(TrackingCode, Description, Weight, DeliveryFee, Destination)
                {
                    this.extraFee = ExtraFee;
                }
                public decimal extraFee
                {
                    get { return ExtraFee; }
                    set
                    {
                        if (value >= 0)
                        {
                            ExtraFee = value;
                        }
                    }
                }
                public override string Title
                {
                    get { return "Express Shipment"; }
                }
                public override decimal EstimatedCost
                {
                    get { return DeliveryFee + (Weight * 5) + ExtraFee; }
                }
                public override void PrintShipment()
                {
                    Console.WriteLine(BasicInfo() + $"\nExtra Fee : {ExtraFee} EGP\n" + CostLine());
                }
                public override string GetTrackingStatus()
                {
                    return $"Shipment {trackingCode} is Out for Delivery.";
                }
                public override decimal CalculateInsurance()
                {
                    return EstimatedCost * 0.08m;
                }
            }

            public class InternationalShipment : Shipment
            {
                private string DestinationCountry = "Unknown";
                private decimal CustomsFee;

                public string destinationCountry
                {
                    get { return DestinationCountry; }
                    set
                    {
                        if (!string.IsNullOrWhiteSpace(value))
                        {
                            DestinationCountry = value;
                        }
                    }
                }
                public decimal customsFee
                {
                    get { return CustomsFee; }
                    set
                    {
                        if (value >= 0)
                        {
                            CustomsFee = value;
                        }
                    }
                }
                public InternationalShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination,
                    decimal CustomsFee, string DestinationCountry) :
                    base(TrackingCode, Description, Weight, DeliveryFee, Destination)
                {
                    this.destinationCountry = DestinationCountry;
                    this.customsFee = CustomsFee;
                }
                public override string Title
                {
                    get { return "International Shipment"; }
                }
                public override decimal EstimatedCost
                {
                    get { return DeliveryFee + (Weight * 5) + CustomsFee; }
                }
                public override void PrintShipment()
                {
                    Console.WriteLine(BasicInfo() + $"\nDestination Country : {DestinationCountry}\nCustoms Fee : {CustomsFee} EGP\n" + CostLine());
                }
                public override string GetTrackingStatus()
                {
                    return $"Shipment {trackingCode} has been Delivered.";
                }
                public override decimal CalculateInsurance()
                {
                    return EstimatedCost * 0.12m;
                }

    
                public virtual string GenerateCustomsReport()
                {
                    return $"Customs Report: {trackingCode} to {DestinationCountry}, customs fee {CustomsFee} EGP.";
                }
            }

            public class PriorityInternationalShipment : InternationalShipment
            {
                public PriorityInternationalShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination,
                    decimal CustomsFee, string DestinationCountry) :
                    base(TrackingCode, Description, Weight, DeliveryFee, Destination, CustomsFee, DestinationCountry)
                {
                }
                public override string Title
                {
                    get { return "Priority International Shipment"; }
                }


                public sealed override string GenerateCustomsReport()
                {
                    return $"PRIORITY Customs Report: {trackingCode} to {destinationCountry}, customs fee {customsFee} EGP (fast-track).";
                }
            }

            public sealed class CompletedShipment : Shipment
            {
                public CompletedShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination) :
                    base(TrackingCode, Description, Weight, DeliveryFee, Destination)
                {
                }
                public override string Title
                {
                    get { return "Completed Shipment"; }
                }
                public override decimal EstimatedCost
                {
                    get { return DeliveryFee + (Weight * 5); }
                }
                public override void PrintShipment()
                {
                    Console.WriteLine(BasicInfo() + "\n" + CostLine() + "\nStatus : Delivered");
                }
                public override string GetTrackingStatus()
                {
                    return $"Shipment {trackingCode} has been Delivered.";
                }
                public override decimal CalculateInsurance()
                {
                    return EstimatedCost * 0.05m;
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
                    string name = shipment is Shipment s ? s.Title : "Shipment";
                    Console.WriteLine($"{name} Insurance : {shipment.CalculateInsurance():F2} EGP");
                }
            }


            public static class DeliveryHelper
            {
                public static void PrintShipmentDetails(Shipment shipment)
                {
                    shipment.PrintShipment();
                    Console.WriteLine($"{shipment.Title} Printed Successfully.");
                }
            }

            public class DeliveryCenter
            {
                public int size = 20;
                public string CenterName;
                private Shipment[] shipments;


                public Driver? Driver { get; set; }

                public DeliveryCenter(string CenterName)
                {
                    this.CenterName = CenterName;
                    shipments = new Shipment[size];
                }
                public Shipment this[int index]
                {
                    get
                    {
                        if (shipments != null && index < shipments.Length && index >= 0)
                        {
                            return shipments[index];
                        }
                        else
                        {
                            return default;
                        }
                    }
                    set
                    {
                        if (shipments != null && index < shipments.Length && index >= 0)
                        {
                            shipments[index] = value;
                        }
                    }
                }
                public Shipment this[string TrackingCode]
                {
                    get
                    {
                        for (int i = 0; i < shipments.Length; i++)
                        {
                            if (shipments[i] != null && TrackingCode == shipments[i].trackingCode)
                            {
                                return shipments[i];
                            }
                        }
                        return null;
                    }
                }
                public bool AddShipment(Shipment shipment)
                {
                    if (shipments == null)
                        return false;
                    for (int i = 0; i < shipments.Length; i++)
                    {
                        if (shipments[i] == null)
                        {
                            shipments[i] = shipment;
                            return true;
                        }
                    }
                    return false;
                }
                public bool RemoveShipment(string TrackingCode)
                {
                    for (int i = 0; i < shipments.Length; i++)
                    {
                        if (shipments[i] != null && shipments[i].trackingCode == TrackingCode)
                        {
                            shipments[i] = null;
                            return true;
                        }
                    }
                    return false;
                }

                public void PrintAllShipments()
                {
                    Console.WriteLine("==========================================");
                    Console.WriteLine("Delivery Center");
                    Console.WriteLine("==========================================");
                    Console.WriteLine($"Driver : {(Driver != null ? Driver.FullName : "Not assigned")}");

                    bool any = false;
                    for (int i = 0; i < shipments.Length; i++)
                    {
                        if (shipments[i] != null)
                        {
                            Console.WriteLine("------------------------------------------");
                            shipments[i].PrintShipment();
                            any = true;
                        }
                    }
                    if (!any)
                        Console.WriteLine("(no shipments)");
                }


                public void PrintTrackingStatuses()
                {
                    Console.WriteLine("Tracking Status");
                    for (int i = 0; i < shipments.Length; i++)
                    {
                        if (shipments[i] != null)
                        {
                            ITrackable trackable = shipments[i];
                            DeliveryReport.PrintShipment(trackable);
                        }
                    }

                }
            }
        }
    }