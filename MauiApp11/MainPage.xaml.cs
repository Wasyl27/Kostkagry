namespace MauiApp11
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
         InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            Random random = new Random();
            int wynik1 = random.Next(1, 37);

            WynikLosowania.Text = $"Wynik tego losowania: {wynik1}";
            

           
        }
    }
}
