using System;
using System.Collections.Generic;

namespace Quiz
{
    public partial class MainPage : ContentPage
    {
        const string Szlak = "TR-58";

        List<Pytania> listaPytan = new List<Pytania>();

        int numerPytania = 0;
        int punkty = 0;

        public MainPage()
        {
            InitializeComponent();

            // Pytanie 1
            listaPytan.Add(new Pytania(
                "Które to schronisko?",
                new string[]
                {
                    "Na Rysiance.",
                    "Na Wielkiej Raczy.",
                    "Na Wielkiej Rycerzowej."
                },
                2,
                "zad1.jpg"
            ));

            // Pytanie 3
            listaPytan.Add(new Pytania(
                "W oddali są widoczne",
                new string[]
                {
                    "Himalaje.",
                    "Alpy.",
                    "Tatry."
                },
                3,
                "zad3.jpg"
            ));

            // Pytanie 2
            listaPytan.Add(new Pytania(
                "Zwierzę na zdjęciu to",
                new string[]
                {
                    "owczarek.",
                    "wilk.",
                    "kozica."
                },
                1,
                "zad2.jpg"
            ));

            // Moje pytanie 
            listaPytan.Add(new Pytania(
                "Która planeta w Układzie Słonecznym jest najgorętsza?",
                new string[]
                {
                    "Wenus.",
                    "Merkury.",
                    "Mars."
                },
                1,
                "zad2.jpg"
                ));


            WyswietlPytanie();
        }

        private void WyswietlPytanie()
        {
            Pytania aktualnePytanie = listaPytan[numerPytania];

            TrescPytania.Text = aktualnePytanie.Tresc;

            Odpowiedz1.Content = aktualnePytanie.Odpowiedzi[0];
            Odpowiedz2.Content = aktualnePytanie.Odpowiedzi[1];
            Odpowiedz3.Content = aktualnePytanie.Odpowiedzi[2];

            ObrazPytania.Source = aktualnePytanie.Obraz;

            Odpowiedz1.IsChecked = false;
            Odpowiedz2.IsChecked = false;
            Odpowiedz3.IsChecked = false;
        }

        private async void Dalej_Clicked(object sender, EventArgs e)
        {
            Pytania aktualnePytanie = listaPytan[numerPytania];

            if (Odpowiedz1.IsChecked == true &&
                aktualnePytanie.PoprawnaOdpowiedz == 1)
            {
                punkty++;
            }

            if (Odpowiedz2.IsChecked &&
                aktualnePytanie.PoprawnaOdpowiedz == 2)
            {
                punkty++;
            }

            if (Odpowiedz3.IsChecked &&
                aktualnePytanie.PoprawnaOdpowiedz == 3)
            {
                punkty++;
            }

            numerPytania++;

            if (numerPytania < listaPytan.Count)
            {
                WyswietlPytanie();
            }
            else
            {
                await DisplayAlert(
                    "Koniec quizu",
                    $"Liczba zdobytych punktów: {punkty}",
                    "OK"
                );

                numerPytania = 0;

                WyswietlPytanie();
            }
        }
    }
}