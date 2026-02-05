using System;

namespace MagazynierApp
{
    public class Produkt
    {
        public string Nazwa { get; set; } = string.Empty;
        public string KodEAN { get; set; } = string.Empty;
        public int Ilosc { get; set; }
        public double Cena { get; set; }

        public override string ToString()
        {
            // Format wyświetlania na liście: Nazwa | EAN | Stan | Cena
            return $"{Nazwa} | EAN: {KodEAN} | Stan: {Ilosc} szt. | Cena: {Cena:N2} zł";
        }
    }
}