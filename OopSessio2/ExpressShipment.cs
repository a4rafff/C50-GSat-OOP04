

namespace OopSessio2;

internal class ExpressShipment : Shipment, ITrackable , IInsurable
{

    private decimal extraFee;
    public decimal ExtraFee{
        get { 
        return extraFee;
        }
        set { extraFee = value > 0 ? value : 0; }
    }

    public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

    public override decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5) + extraFee;
        }
    }


    public override void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Extra Fee: {ExtraFee}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        Console.WriteLine("ExpressShipment");
    }

    public override void PrintShipmentName()
    {
        Console.WriteLine("Express Shipment Printed Successfully.");
    }

    public string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} is Out for Delivery.";
    }

    public decimal CalculateInsurance()
    {

        return EstimatedCost * 0.08m;

    }

}
