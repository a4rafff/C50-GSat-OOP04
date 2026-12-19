
namespace OopSessio2;

internal class StandardShipment : Shipment, ITrackable , IInsurable
{
    public StandardShipment(string trackingCode , string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }


    public override decimal EstimatedCost
    {
        get {
             return DeliveryFee + (Weight * 5);
        }
    }

    public override void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        Console.WriteLine("StandardShipment");
    }

    public override void PrintShipmentName()
    {
        Console.WriteLine("Standard Shipment Printed Successfully.");
    }

    public string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} is Ready.";
    }

    public decimal CalculateInsurance(){

        return EstimatedCost * 0.05m;
    
    }

}
