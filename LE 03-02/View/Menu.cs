using LE_03_02.Controller;

namespace LE_02_04.View;

public class Menu

{
    public class ShopMenu
    {
        public static void Start()
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("Willkommen bei Auto9000");
            Console.WriteLine("==================================================");
            Console.WriteLine();

            while (true)
            {
                Console.WriteLine("Wähle eine Kategorie:");
                Console.WriteLine("1. Neues Fahrzeug anlegen");
                Console.WriteLine("2. Alle Fahrzeuge anzeigen");
                Console.WriteLine("3. Mietpreis berechnen");
                Console.WriteLine("4. Spiel beenden");
                Console.WriteLine();
                Console.WriteLine("Kategorie wählen.");

                string input = Console.ReadKey(true).KeyChar.ToString();
                Console.WriteLine();

                if (int.TryParse(input, out int userInput))
                {
                    switch (userInput)
                    {
                        case 1:
                            Console.WriteLine("Fahrzeug wird angelegt.\n");
                            AddVehicle.AddNewVehicle();
                            break;
                        case 2:
                            Console.WriteLine("Fahrzeugliste.\n");
                            ShowVehicle.ShowAllVehicles();
                            break;
                        case 3:
                            Console.WriteLine("Mietpreis wird berechnet.");
                            Calculation.CalculatePrice();
                            break;
                        case 4:
                            Console.WriteLine("Das Programm wird beendet. Auf Wiedersehen!");
                            return;
                        default:
                            Console.WriteLine("Fehler: Ungültige Auswahl!");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Bitte geben Sie eine gültige Zahl ein.");
                }
            }
        }
    }
}
