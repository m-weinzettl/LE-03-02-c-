namespace LE_03_02.Model;

public class LKW : Vehicle
{
    private double loadCapacity { get; set; }
    private string bedType { get; set; }
    private int amountAchses { get; set; }

    public LKW(string producer, string model, int releaseYear, string plateSign, 
        double loadCapacity, string bedType, int amountAchses) 
        : base(producer, model, releaseYear, plateSign)
    {
        this.loadCapacity = loadCapacity;
        this.bedType = bedType;
        this.amountAchses = amountAchses;
    }
    
    public override void ShowDetails()
    {
        base.ShowDetails();
        Console.WriteLine($"Nutzlast: {loadCapacity}t, Aufbau: {bedType}, Achsen: {amountAchses}");
    }
    
    public override double CalculatePrieceVehicle(int days)
    {
        int rentPriceLkw = 290;
        return days * rentPriceLkw;
    }
}


// todo Nutzlast, Aufbau, Achsanzahl