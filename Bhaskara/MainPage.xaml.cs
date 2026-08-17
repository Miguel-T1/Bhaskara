namespace Bhaskara
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void btCalcular_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txA.Text) ||
                string.IsNullOrWhiteSpace(txB.Text) ||
                string.IsNullOrWhiteSpace(txC.Text))
            {
                await DisplayAlertAsync("Aviso", "Preencha todos os campos.", "OK");
                return;
            }

            float fA = Convert.ToSingle(txA.Text);
            float fB = Convert.ToSingle(txB.Text);
            float fC = Convert.ToSingle(txC.Text);

            float fDelta = (fB * fB) - (4 * fA * fC);

            txDelta.Text = String.Format("{0:f2}", fDelta);

            if (fDelta < 0)
            {
                txX1.Text = "Não possui raízes reais";
                txX2.Text = "";
            }
            else if (fDelta == 0)
            {
                float fX1 = -fB / (2 * fA);

                txX1.Text = String.Format("{0:f2}", fX1);
                txX2.Text = "";
            }
            else
            {
                float fX1 = (-fB + MathF.Sqrt(fDelta)) / (2 * fA);
                float fX2 = (-fB - MathF.Sqrt(fDelta)) / (2 * fA);

                txX1.Text = String.Format("{0:f2}", fX1);
                txX2.Text = String.Format("{0:f2}", fX2);
            }
        }
    }
}