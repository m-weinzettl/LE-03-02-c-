using System;
using LE_03_02.Model;

namespace LE_03_02.Controller
{
    public class ShowVehicle
    {
        public static void ShowAllVehicles()
        {
            int index = 1;

            foreach (Vehicle v in AddVehicle.Vehicles)
            {
                Console.WriteLine($"Fahrzeug {index}:");
                v.ShowDetails();
                Console.WriteLine();
                
                index++;
            }
        }
    }
}
