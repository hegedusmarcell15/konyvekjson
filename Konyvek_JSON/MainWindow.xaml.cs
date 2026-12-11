using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace Konyvek_JSON
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Konyv> konyvek = new List<Konyv>();

        public MainWindow()
        {
            InitializeComponent();
            Load();
        }
        private void Load()
        {
            string konyvekstring = File.ReadAllText("konyvek.json");
            konyvek = JsonSerializer.Deserialize<Konyvtar>(konyvekstring).konyvtar;
            dataGrid1.ItemsSource = konyvek;

            if (konyvek.Count > 0)
            {
                dataGrid1.SelectedIndex = 0;
            }
        }

        private void Kiválasztás(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid1.SelectedItem is not Konyv kijelolt)
            {
                return;
            }

            cim.Text = kijelolt.cim;
            szerzok.Text = string.Join(", ", kijelolt.szerzok);
            kiadoNev.Text = kijelolt.kiado.nev;
            kiadasEv.Text = kijelolt.kiado.kiadas_ev.ToString();
            orszag.Text = kijelolt.kiado.orszag;
            oldalszam.Text = kijelolt.oldalszam.ToString();
            kategoriak.Text = string.Join(", ", kijelolt.kategoriak);
            ar.Text = kijelolt.ar.ToString();
            elkeszult.IsChecked = kijelolt.elkeszult;
        }

        private void Hozzáad(object sender, RoutedEventArgs e)
        {
            Konyv uj = new Konyv { kiado = new Kiado() };
            if (!Kitolt(uj))
            {
                return;
            }
            konyvek.Add(uj);
            dataGrid1.Items.Refresh();
            Mentés();
        }
        private void Törlés(object sender, RoutedEventArgs e)
        {
            if (dataGrid1.SelectedItem is Konyv kijelolt)
            {
                konyvek.Remove(kijelolt);
                dataGrid1.Items.Refresh();
                Mentés();
            }
        }

        private void Modositas(object sender, RoutedEventArgs e)
        {
            if (dataGrid1.SelectedItem is not Konyv kijelolt || !Kitolt(kijelolt))
            {
                return;
            }
            dataGrid1.Items.Refresh();
            Mentés();
        }

<<<<<<< HEAD
        // A mezők tartalmát beírja a könyvbe. Hibás szám esetén nem módosít semmit.
        private bool Kitolt(Konyv konyv)
=======

        private void Kitolt(Konyv konyv)
>>>>>>> 938d1ee (The programe is ready)
        {
            if (string.IsNullOrWhiteSpace(cim.Text)
                || !int.TryParse(kiadasEv.Text, out int ev)
                || !int.TryParse(oldalszam.Text, out int oldal)
                || !int.TryParse(ar.Text, out int forint))
            {
                MessageBox.Show("A cím kötelező, a kiadás éve, az oldalszám és az ár egész szám legyen!");
                return false;
            }

            konyv.cim = cim.Text;
            konyv.szerzok = Szétválaszt(szerzok.Text);
            konyv.kiado.nev = kiadoNev.Text;
            konyv.kiado.kiadas_ev = ev;
            konyv.kiado.orszag = orszag.Text;
            konyv.oldalszam = oldal;
            konyv.kategoriak = Szétválaszt(kategoriak.Text);
            konyv.ar = forint;
            konyv.elkeszult = elkeszult.IsChecked == true;
            return true;
        }
        private static List<string> Szétválaszt(string szoveg)
        {
            return szoveg.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        }
        private void Mentés()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajlba = JsonSerializer.Serialize(new Konyvtar { konyvtar = konyvek }, options);
            File.WriteAllText("konyvek.json", fajlba);
        }
    }
}
