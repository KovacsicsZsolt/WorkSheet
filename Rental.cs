using System;
using System.Collections.Generic;
using System.Text;

namespace BikeRentalCLI
{
    internal class Rental
    {
        public int Id {  get; set; }
        public string Station { get; set; }
        public string Bike_Type { get; set; }
        public string Customer_Type { get; set; }
        public string Day {  get; set; }
        public int Rent_Lenght { get; set; }
        public double Range { get; set; }
        public int Price_Huf { get; set; }
        public int Rating { get; set; }

        public override string ToString() =>
            $"\t[{Id}] {Station}, {Day}: {Bike_Type} ({Customer_Type})\n" +
            $"\t{Rent_Lenght, 8} perc, {Range} km, díj: {Price_Huf:C0}, értékelés: {Rating}";

    }
}
