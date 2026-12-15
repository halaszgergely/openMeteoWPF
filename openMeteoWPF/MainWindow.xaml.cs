using openmeteowpf.Services;
using openMeteoWPF.Model;
using openMeteoWPF.Services;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace openMeteoWPF
{
    public partial class MainWindow : Window
    {
        Hetnapos hetnapos = null;
        sun napAdat = null;

        string hetnaposurl = "https://api.open-meteo.com/v1/forecast?latitude=48.1033&longitude=20.7781&hourly=temperature_2m,precipitation&timezone=auto";
        string sunurl = "https://api.open-meteo.com/v1/forecast?latitude=48.1033&longitude=20.7781&daily=sunrise,sunset&timezone=auto";

        public MainWindow()
        {
            InitializeComponent();
            LoadOpenMeteo();
            LoadSun();
        }

        private async void LoadOpenMeteo()
        {
            hetnapos = await HetnaposService.GetHetnapos(hetnaposurl);

            if (hetnapos != null)
            {
                List<string> napok = new List<string>();
                List<string> orak = new List<string>();

                foreach (var d in hetnapos.hourly.time)
                {
                    napok.Add(d.Split('T')[0]);
                    orak.Add(d.Split('T')[1]);
                }

                nap.ItemsSource = napok.Distinct().ToList();
                ora.ItemsSource = orak.Distinct().ToList();

                nap.SelectedIndex = 0;
                ora.SelectedIndex = 0;
                GetHo();
            }
        }

        private void GetHo()
        {
            if (hetnapos != null && nap.SelectedIndex >= 0 && ora.SelectedIndex >= 0)
            {
                int index = ora.SelectedIndex + (nap.SelectedIndex * 24);
                fok.Content = hetnapos.hourly.temperature_2m[index] + " °C";
                csap.Content = hetnapos.hourly.precipitation[index] + " mm";
            }
        }

        private void napChanged(object sender, SelectionChangedEventArgs e)
        {
            GetHo();
            LoadSun();
        }

        private void oraChanged(object sender, SelectionChangedEventArgs e)
        {
            GetHo();
        }

        private async void LoadSun()
        {
            napAdat = await SunService.GetSun(sunurl);

            if (napAdat != null)
            {
                kelte.Content = napAdat.daily.sunrise[0].Split('T')[1];
                nyugta.Content = napAdat.daily.sunset[0].Split('T')[1];
            }
        }
    }
}