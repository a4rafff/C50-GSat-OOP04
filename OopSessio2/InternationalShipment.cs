

namespace OopSessio2;

internal class InternationalShipment : Shipment, ITrackable, IInsurable
{

    private string destinationCountry;
    private decimal customsFee;
    public string DestinationCountry {

        get { return destinationCountry; }
        set {
            destinationCountry = string.IsNullOrWhiteSpace(value) ? "Unknown" : value;
        }

    }

    public decimal CustomsFee { 
        get {
            return customsFee;
        } set {
            customsFee = value > 0 ? value : 0;
        } }

    public override decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5) + customsFee;
        }
    }

    public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal customsFee , string destinationCountry) : base(trackingCode, description, weight, deliveryFee, destination)
    {
        CustomsFee = customsFee;
        DestinationCountry = destinationCountry; 

    }

    public override void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        Console.WriteLine($"Destination Country : {DestinationCountry}");
        Console.WriteLine("InternationalShipment");
    }

    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine("International Customs Report");
    }


    public override void PrintShipmentName()
    {
        Console.WriteLine("International Shipment Printed Successfully.");
    }

    public string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} has been Delivered.";
    }

    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.012m;
    }
}
