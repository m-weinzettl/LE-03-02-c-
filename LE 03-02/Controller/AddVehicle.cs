using System;
using System.Collections.Generic;
using LE_03_02.Model;

namespace LE_03_02.Controller
{
    public class AddVehicle
    {
        internal static LinkedList<Vehicle> Vehicles = new LinkedList<Vehicle>();
        
        public static void AddStaticVehicle()
        {
            Bike bike1 = new Bike("Kawasaki", "Ninja R", 2021, "LB-420", 1000, "Race");
            LKW lkw1 = new LKW("Scania", "200", 2019, "LB-421", 24000, "Sattel", 4);
            PKW pkw1 = new PKW("Skoda", "Octavia RS", 2017, "LB-42O", 55, 5, "Kombi");
            
            Vehicles.AddLast(bike1);
            Vehicles.AddLast(lkw1);
            Vehicles.AddLast(pkw1);
        }
        
        public static void AddNewVehicle()
        {
            
            Console.Write("Welche Art Fahrzeug wird angelegt? 1(PKW), 2(LKW), 3(BIKE): ");
            string inputTypeChoose = Console.ReadLine();

            if (inputTypeChoose == "1")
            {
                Console.WriteLine("\n--- PKW Daten eingeben ---");
                Console.Write("Marke: ");
                string producerInput = Console.ReadLine();
                Console.Write("Modell: ");
                string modelInput = Console.ReadLine();
                Console.Write("Baujahr: ");
                int releaseYearInput = int.Parse(Console.ReadLine());
                Console.Write("Kennzeichen: ");
                string plateSignInput = Console.ReadLine();
                Console.Write("Tankgröße (L): ");
                int tankInput = int.Parse(Console.ReadLine());
                Console.Write("Anzahl Türen: ");
                int amountDoorsInput = int.Parse(Console.ReadLine());
                Console.Write("Fahrzeugtyp (Kombi, Limousine, etc.): ");
                string typeInput = Console.ReadLine();
                
                PKW pkw = new PKW(producerInput, modelInput, releaseYearInput,
                    plateSignInput, tankInput, amountDoorsInput, typeInput);
                
                Vehicles.AddLast(pkw);
                Console.WriteLine("PKW erfolgreich angelegt!\n");
            }
            else if (inputTypeChoose == "2")
            {
                Console.WriteLine("\n--- LKW Daten eingeben ---");
                Console.Write("Marke: ");
                string producerInput = Console.ReadLine();
                Console.Write("Modell: ");
                string modelInput = Console.ReadLine();
                Console.Write("Baujahr: ");
                int releaseYearInput = int.Parse(Console.ReadLine());
                Console.Write("Kennzeichen: ");
                string plateSignInput = Console.ReadLine();
                Console.Write("Nutzlast (in t): ");
                double loadInput = double.Parse(Console.ReadLine());
                Console.Write("Aufbau (Pritsche, Kipper, etc.): ");
                string bedInput = Console.ReadLine();
                Console.Write("Anzahl Achsen: ");
                int achsesInput = int.Parse(Console.ReadLine());

                LKW lkw = new LKW(producerInput, modelInput, releaseYearInput, 
                    plateSignInput, loadInput, bedInput, achsesInput);

                Vehicles.AddLast(lkw);
                Console.WriteLine("LKW erfolgreich angelegt!\n");
            }
            else if (inputTypeChoose == "3")
            {
                Console.WriteLine("\n--- BIKE Daten eingeben ---");
                Console.Write("Marke: ");
                string producerInput = Console.ReadLine();
                Console.Write("Modell: ");
                string modelInput = Console.ReadLine();
                Console.Write("Baujahr: ");
                int releaseYearInput = int.Parse(Console.ReadLine());
                Console.Write("Kennzeichen: ");
                string plateSignInput = Console.ReadLine();
                Console.Write("Hubraum (ccm): ");
                double ccmInput = double.Parse(Console.ReadLine());
                Console.Write("Typ (Chopper, Enduro, etc.): ");
                string typeInput = Console.ReadLine();

                Bike bike = new Bike(producerInput, modelInput, releaseYearInput, 
                    plateSignInput, ccmInput, typeInput);

                Vehicles.AddLast(bike);
                Console.WriteLine("BIKE erfolgreich angelegt!\n");
            }
            else
            {
                Console.WriteLine("Ungültige Auswahl!\n");
            }
        }
    }
}