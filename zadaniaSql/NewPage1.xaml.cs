using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace zadaniaSql;

public partial class NewPage1 : ContentPage
{
    ProduktDatabase _db;
    List<Produkt> _wszystkieProdukty = new();

    public NewPage1(ProduktDatabase db)
    {
        InitializeComponent();
        _db = db;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await OdswiezListe();
    }

    async Task OdswiezListe()
    {
        if (_db == null) return;

        _wszystkieProdukty = await _db.PobierzWszystkieAsync();
        int kupioneCount = _wszystkieProdukty.Count(p => p.CzyKupiony);
        LabelBought.Text = $"Kupione: {kupioneCount}/{_wszystkieProdukty.Count}";
        if (FiltrujSwitch.IsToggled)
            ProduktyCollection.ItemsSource = _wszystkieProdukty.Where(p => !p.CzyKupiony).ToList();
        else
            ProduktyCollection.ItemsSource = _wszystkieProdukty;
    }

    async void OnDodajClicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(NazwaEntry.Text))
        {
            int.TryParse(IloscEntry.Text, out int ilosc);
            if (ilosc <= 0) ilosc = 1;

            await _db.ZapiszAsync(new Produkt
            {
                Nazwa = NazwaEntry.Text,
                Ilosc = ilosc,
                CzyKupiony = false
            });

            NazwaEntry.Text = string.Empty;
            IloscEntry.Text = string.Empty;
            await OdswiezListe();
        }
    }

    async void OnCheckBoxChanged(object sender, CheckedChangedEventArgs e)
    {
        var cb = (CheckBox)sender;
        var produkt = (Produkt)cb.BindingContext;
        if (produkt != null && produkt.CzyKupiony != e.Value)
        {
            produkt.CzyKupiony = e.Value;
            await _db.ZapiszAsync(produkt);
            await OdswiezListe();
        }
    }

    async void OnUsunKupioneClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Potwierdzenie", "Usunąć kupione produkty?", "Tak", "Nie");
        if (confirm)
        {
            await _db.UsunKupioneAsync();
            await OdswiezListe();
        }
    }

    async void OnFilterToggled(object sender, ToggledEventArgs e) => await OdswiezListe();
}