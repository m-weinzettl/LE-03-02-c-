using LE_03_02.Interfaces;

namespace LE_03_02.Model
{
    public abstract class Vehicle : CalculatePriece
    {
        // protected, damit die Kindklassen später auf die Eigenschaften zugreifen können
        protected string Producer { get; set; }
        protected string Model { get; set; }
        protected int ReleaseYear { get; set; }
        protected internal string PlateSign { get; set; }

        public Vehicle(string producer, string model, int releaseYear, string plateSign)
        {
            Producer = producer;
            Model = model;
            ReleaseYear = releaseYear;
            PlateSign = plateSign;
        }


        // virtual erlaubt es den Kindklassen, diese Methode zu erweitern
        public virtual void ShowDetails()
        {
            Console.WriteLine($"Hersteller: {Producer}, Modell: {Model}, Baujahr: {ReleaseYear}, Kennzeichen: {PlateSign}");
        }
        
        public abstract double CalculatePrieceVehicle(int  days);
    }
}