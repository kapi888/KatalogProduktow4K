using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace KatalogProduktow4K
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Produkt> produkty { get; set; } = new ObservableCollection<Produkt>();

        public MainWindow()
        {
            InitializeComponent();

            KategorieComboBox.ItemsSource = new string[] { "Elektronika", "Odzież", "Książki", "Meble" };
            KategorieComboBox.SelectedIndex = 0;

            produkty.Add(new Produkt { Nazwa = "Laptop", Cena = 3500, Ilosc = 5, Kategoria = "Elektronika" });
            produkty.Add(new Produkt { Nazwa = "Koszula", Cena = 120, Ilosc = 10, Kategoria = "Odzież" });
            produkty.Add(new Produkt { Nazwa = "Słuchawki", Cena = 250, Ilosc = 0, Kategoria = "Elektronika" });
            produkty.Add(new Produkt { Nazwa = "Monitor", Cena = 1200, Ilosc = 4, Kategoria = "Elektronika" });
            produkty.Add(new Produkt { Nazwa = "Kurtka", Cena = 450, Ilosc = 6, Kategoria = "Odzież" });
            produkty.Add(new Produkt { Nazwa = "Lalka (powieść)", Cena = 45, Ilosc = 15, Kategoria = "Książki" });
            produkty.Add(new Produkt { Nazwa = "Atlas świata", Cena = 88, Ilosc = 0, Kategoria = "Książki" });
            produkty.Add(new Produkt { Nazwa = "Krzesło biurowe", Cena = 317, Ilosc = 8, Kategoria = "Meble" });

            DataContext = this;
        }

        private void Przelicz(object sender, RoutedEventArgs e)
        {
            if (!produkty.Any())
            {
                StatystykiTextBlock.Text = "Katalog jest pusty.";
                return;
            }

            int liczbaProduktow = produkty.Count();
            double wartosc = produkty.Sum(p => p.Cena * p.Ilosc);
            double srednia = produkty.Average(p => p.Cena);
            Produkt najdrozszy = produkty.OrderByDescending(p => p.Cena).First();
            int brakNaStanie = produkty.Count(p => p.Ilosc == 0);
            string kategorie = string.Join(", ", produkty.Select(p => p.Kategoria).Distinct());

            StatystykiTextBlock.Text =
                $"Liczba produktów: {liczbaProduktow}\n" +
                $"Wartość magazynu: {wartosc:F2} zł\n" +
                $"Średnia cena: {srednia:F2} zł\n" +
                $"Najdroższy produkt: {najdrozszy.Nazwa}\n" +
                $"Brak na stanie: {brakNaStanie}\n" +
                $"Kategorie: {kategorie}";
        }

        private void PokazZaznaczony(object sender, SelectionChangedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is not Produkt p) return;

            NazwaTextBox.Text = p.Nazwa;
            CenaTextBox.Text = p.Cena.ToString("F2");
            IloscTextBox.Text = p.Ilosc.ToString();
            KategorieComboBox.SelectedItem = p.Kategoria;
        }

        private void Zapisz(object sender, RoutedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is not Produkt p)
            {
                WynikTextBlock.Text = "Zaznacz produkt na liście, aby zapisać zmiany.";
                return;
            }

            string nowaNazwa = NazwaTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(nowaNazwa))
            {
                WynikTextBlock.Text = "Nazwa produktu nie może być pusta.";
                return;
            }

            string cenaTekst = CenaTextBox.Text.Trim().Replace('.', ',');
            if (!double.TryParse(cenaTekst, out double cena) || cena < 0)
            {
                WynikTextBlock.Text = "Niepoprawna wartość ceny";
                return;
            }

            if (!int.TryParse(IloscTextBox.Text.Trim(), out int ilosc) || ilosc < 0)
            {
                WynikTextBlock.Text = "Niepoprawna wartość ilości";
                return;
            }

            p.Nazwa = nowaNazwa;
            p.Cena = cena;
            p.Ilosc = ilosc;
            p.Kategoria = KategorieComboBox.SelectedItem as string ?? p.Kategoria;

            WynikTextBlock.Text = $"Zapisano zmiany dla produktu: {p.Nazwa}";
        }

        private void Oblicz(object sender, RoutedEventArgs e)
        {
            string cenaTekst = CenaTextBox.Text.Trim().Replace('.', ',');

            if (!double.TryParse(cenaTekst, out double cena) || cena < 0)
            {
                WynikTextBlock.Text = "Niepoprawna wartość ceny";
                return;
            }

            if (!int.TryParse(IloscTextBox.Text.Trim(), out int ilosc) || ilosc < 0)
            {
                WynikTextBlock.Text = "Niepoprawna wartość ilości";
                return;
            }

            string kategoria = KategorieComboBox.SelectedItem as string ?? "brak kategorii";

            double wartoscZamowienia = cena * ilosc;

            if (PromocjaCheckBox.IsChecked == true)
            {
                wartoscZamowienia *= 0.9;
            }

            string nazwa = string.IsNullOrWhiteSpace(NazwaTextBox.Text)
                ? "Produkt bez nazwy"
                : NazwaTextBox.Text.Trim();

            WynikTextBlock.Text = $"{nazwa} ({kategoria}): {wartoscZamowienia:F2} zł";
        }

        private void DodajProdukt(object sender, RoutedEventArgs e)
        {
            string nazwa = NazwaTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(nazwa))
            {
                MessageBox.Show("Podaj nazwę produktu.", "Błąd",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string cenaTekst = CenaTextBox.Text.Trim().Replace('.', ',');
            if (!double.TryParse(cenaTekst, out double cena) || cena < 0)
            {
                MessageBox.Show("Podaj poprawną, nieujemną cenę.", "Błąd",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(IloscTextBox.Text.Trim(), out int ilosc) || ilosc < 0)
            {
                MessageBox.Show("Podaj poprawną, nieujemną ilość.", "Błąd",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string kategoria = KategorieComboBox.SelectedItem as string ?? "brak kategorii";

            produkty.Add(new Produkt
            {
                Nazwa = nazwa,
                Cena = cena,
                Ilosc = ilosc,
                Kategoria = kategoria
            });
        }

        private void UsunProdukt(object sender, RoutedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is Produkt wybranyProdukt)
            {
                MessageBoxResult wynik = MessageBox.Show(
                    $"Czy na pewno chcesz usunąć produkt: {wybranyProdukt.Nazwa}?",
                    "Potwierdzenie", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (wynik == MessageBoxResult.Yes)
                {
                    produkty.Remove(wybranyProdukt);
                }
            }
            else
            {
                MessageBox.Show("Nie wybrano produktu do usunięcia.", "Błąd",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}