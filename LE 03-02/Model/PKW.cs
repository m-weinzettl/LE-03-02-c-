namespace LE_03_02.Model
{
    public class PKW : Vehicle
    {
        protected double tankCapacity { get; set; }
        protected int amountDoors { get; set; }
        protected string type { get; set; }

        public PKW(string producer, string model, int releaseYear, string plateSign, 
            double tankCapacity, int amountDoors, string type) 
            : base(producer, model, releaseYear, plateSign)
        {
            this.tankCapacity = tankCapacity;
            this.amountDoors = amountDoors;
            this.type = type;
        }

        public override void ShowDetails()
        {
            base.ShowDetails();
            Console.WriteLine($"Tankinhalt: {tankCapacity}L, Türen: {amountDoors}, Typ: {type}");
        }

        public override double CalculatePrieceVehicle(int days)
        {
            int rentPricePkw = 150;
            return days * rentPricePkw;
        }
    }
}