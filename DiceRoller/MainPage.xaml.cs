namespace DiceRoller
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
             InitializeComponent();
        }
        private void SorteioButton_Clicked(object sender, EventArgs e)
        {
            //Sortear um Número aleatório
            Random aleatorio = new Random();
            int numeroSorteado = aleatorio.Next(1,7);
            ResultadoLabel.Text = numeroSorteado.ToString();
            DadoImage.Source = $"dado{numeroSorteado}.png";
        }
    }
}
