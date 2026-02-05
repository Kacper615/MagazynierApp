using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Newtonsoft.Json;

namespace MagazynierApp
{
    public partial class MainWindow : Window
    {
      
        public ObservableCollection<Produkt> Magazyn { get; set; } = new ObservableCollection<Produkt>();
        private string sciezkaPliku = "magazyn_baza.json";

        public MainWindow()
        {
            InitializeComponent();
            WczytajZBazy();
            ListaProduktow.ItemsSource = Magazyn;
        }

        // --- WALIDACJA I ZAPIS ---
        private void Zapisz_Click(object sender, RoutedEventArgs e)
        {
            // Walidacja czy pola nie są puste
            if (string.IsNullOrWhiteSpace(InpNazwa.Text) || string.IsNullOrWhiteSpace(InpEAN.Text))
            {
                LblStatus.Text = "BŁĄD: Uzupełnij Nazwę i EAN!";
                return;
            }

            // Walidacja liczby (Ilość)
            if (!int.TryParse(InpIlosc.Text, out int qty) || qty < 0)
            {
                LblStatus.Text = "BŁĄD: Ilość musi być liczbą dodatnią!";
                return;
            }

            // Walidacja liczby (Cena)
            string cenaText = InpCena.Text.Replace(".", ",");
            if (!double.TryParse(cenaText, out double prc) || prc < 0)
            {
                LblStatus.Text = "BŁĄD: Cena musi być liczbą!";
                return;
            }

            // Sprawdzenie edycji (po kodzie EAN)
            var produkt = Magazyn.FirstOrDefault(p => p.KodEAN == InpEAN.Text);

            if (produkt != null)
            {
                produkt.Nazwa = InpNazwa.Text;
                produkt.Ilosc = qty;
                produkt.Cena = prc;
                LblStatus.Text = "Zaktualizowano produkt.";
            }
            else
            {
                Magazyn.Add(new Produkt { Nazwa = InpNazwa.Text, KodEAN = InpEAN.Text, Ilosc = qty, Cena = prc });
                LblStatus.Text = "Dodano nowy towar.";
            }

            ZapiszDoBazy();
            ListaProduktow.Items.Refresh();
            WyczyscPola();
        }

        // --- USUWANIE ---
        private void Usun_Click(object sender, RoutedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is Produkt wybrany)
            {
                Magazyn.Remove(wybrany);
                ZapiszDoBazy();
                LblStatus.Text = "Usunięto z magazynu.";
                WyczyscPola();
            }
            else
            {
                LblStatus.Text = "Zaznacz towar na liście!";
            }
        }

        // --- WYSZUKIWANIE ---
        private void TxtSzukaj_TextChanged(object sender, TextChangedEventArgs e)
        {
            string fraza = TxtSzukaj.Text.ToLower();
            var filtrowane = Magazyn.Where(p => p.Nazwa.ToLower().Contains(fraza)).ToList();
            ListaProduktow.ItemsSource = filtrowane;
        }

        // --- EDYCJA PO KLIKNIĘCIU ---
        private void ListaProduktow_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is Produkt p)
            {
                InpNazwa.Text = p.Nazwa;
                InpEAN.Text = p.KodEAN;
                InpIlosc.Text = p.Ilosc.ToString();
                InpCena.Text = p.Cena.ToString();
                LblStatus.Text = "Edytujesz produkt...";
            }
        }

        // --- BAZA DANYCH (JSON) ---
        private void ZapiszDoBazy()
        {
            string json = JsonConvert.SerializeObject(Magazyn, Formatting.Indented);
            File.WriteAllText(sciezkaPliku, json);
        }

        private void WczytajZBazy()
        {
            if (File.Exists(sciezkaPliku))
            {
                string json = File.ReadAllText(sciezkaPliku);
                var dane = JsonConvert.DeserializeObject<ObservableCollection<Produkt>>(json);
                if (dane != null) Magazyn = dane;
            }
        }

        private void WyczyscPola()
        {
            InpNazwa.Clear(); InpEAN.Clear(); InpIlosc.Clear(); InpCena.Clear();
        }
    }
}