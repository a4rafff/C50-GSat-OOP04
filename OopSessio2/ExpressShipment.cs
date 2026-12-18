

namespace OopSessio2;

internal class ExpressShipment : Shipment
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

    public override decimal EstimatedCost => base.EstimatedCost + ExtraFee;


    public override void PrintShipment()
    {
        base.PrintShipment();
        Console.WriteLine($"Extra Fee: {ExtraFee}");
        Console.WriteLine("ExpressShipment");
    }

    public override void PrintShipmentName()
    {
        Console.WriteLine("Express Shipment Printed Successfully.");
    }

}
