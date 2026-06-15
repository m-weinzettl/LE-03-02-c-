namespace LE_03_02.Model;

public class Bike : Vehicle
{
    private double ccm { get; set; }
    private string type { get; set; } // Chopper, Cross, etc..

    public Bike(string producer, string model, int releaseYear, string plateSign,
        double ccm, string type) 
        : base(producer, model, releaseYear, plateSign)
    {
        this.ccm = ccm;
        this.type = type;
    }
    
    public override void ShowDetails()
    {
        base.ShowDetails();
        Console.WriteLine($"CCM: {ccm}, Tpy: {type}");
    }
    
    public override double CalculatePrieceVehicle(int days)
    {
        int rentPriceBike = 90;
        return days * rentPriceBike;
    }
}

// todo HUbraum, Type ( Chopper, Enduro…) 
