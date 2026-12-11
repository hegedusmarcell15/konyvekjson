using System.IO;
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
    }
}
