using System;
using LE_03_02.Model;

namespace LE_03_02.Controller
{
    public class Calculation
    {
        public static void CalculatePrice()
        {
            Console.Write("Geben Sie das Kennzeichen des Fahrzeugs ein: ");
            string inputPlate = Console.ReadLine();

            // Fahrzeug in der vorhandenen Liste suchen
            Vehicle foundVehicle = null;
            foreach (Vehicle v in AddVehicle.Vehicles)
            {
                if (v.PlateSign == inputPlate)
                {
                    foundVehicle = v;
                    break;
                }
            }

            if (foundVehicle == null)
            {
                Console.WriteLine("Fahrzeug mit diesem Kennzeichen wurde nicht gefunden!\n");
                return;
            }

            Console.Write("Wie lange wird gemietet in Tagen?: ");
            string inputDays = Console.ReadLine();

            if (int.TryParse(inputDays, out int daysRent))
            {
                // Hier nutzen wir das Interface polymorph auf dem gefundenen Objekt!
                // Es wird kein neues Objekt erstellt, sondern das aus der Liste berechnet.
                double calculatedPrice = foundVehicle.CalculatePrieceVehicle(daysRent);
                Console.WriteLine($"Der Gesamtpreis beträgt: {calculatedPrice}€\n");
            }
            else
            {
                Console.WriteLine("Ungültige Eingabe für die Tage!\n");
            }
        }
    }
}