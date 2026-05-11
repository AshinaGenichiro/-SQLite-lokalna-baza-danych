

namespace zadaniaSql
{
    public partial class MainPage : ContentPage
    {
        NotatkaDatabase baza = new NotatkaDatabase();
        Notatka edytowanaNotatka = null;
        public MainPage()
        {
            InitializeComponent();
        }
        async Task OdswiezListeAsync()
        {
            var notatki = await baza.PobierzWszystkieAsync();
            NotatkiLista.ItemsSource = notatki;
        }

        async void onSaveButtonClicked(object sender,EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleEntry.Text))
            {
                await DisplayAlert("Błąd", "Podaj tytuł notatki.", "OK");
                return;
            }
            if (edytowanaNotatka != null)
            {
                edytowanaNotatka.Tytul = TitleEntry.Text.Trim();
                edytowanaNotatka.Tresc = EditorEntry.Text?.Trim() ?? "";
                await baza.ZapiszAsync(edytowanaNotatka);
                edytowanaNotatka = null;
                AddNoteButton.Text = "Dodaj notatkę";
            }
            else
            {

                var notatka = new Notatka
                {
                    Tytul = TitleEntry.Text.Trim(),
                    Tresc = EditorEntry.Text?.Trim() ?? "",
                    DataUtworzenia = DateTime.Now
                };
                await baza.ZapiszAsync(notatka);
            }
            TitleEntry.Text = "";
            EditorEntry.Text = "";
            await OdswiezListeAsync();
        }
        async void OnNotatkaSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is not Notatka notatka)
                return;
            NotatkiLista.SelectedItem = null;
            string akcja = await DisplayActionSheet(
                notatka.Tytul, "Anuluj", null, "Edytuj", "Usuń");

            if (akcja == "Edytuj")
            {
                edytowanaNotatka = notatka;
                TitleEntry.Text = notatka.Tytul;
                EditorEntry.Text = notatka.Tresc;
                AddNoteButton.Text = "Zapisz zmiany";
            }
            else if (akcja == "Usuń")
            {
                bool potwierdzone = await DisplayAlert(
                    "Potwierdzenie",
                    $"Czy na pewno chcesz usunąć notatkę \"{notatka.Tytul}\"?",
                    "Usuń", "Anuluj");

                if (potwierdzone)
                {
                    await baza.UsunNotatkeAsync(notatka);
                    await OdswiezListeAsync();
                }
            }
        }
    }
}

