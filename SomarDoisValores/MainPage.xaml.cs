namespace SomarDoisValores
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void btnSomar_Clicked(object sender, EventArgs e)
        {
            try
            {
                int v1 = Convert.ToInt32(txtValor1.Text);
                int v2 = Convert.ToInt32(txtValor2.Text);
                int resultado = v1 + v2;
                lblResultado.Text = "Resultado: " + resultado.ToString();
            }
            catch (Exception)
            {
                DisplayAlert("ERRO", "Informe os valoes corretamente", "OK");
            }
        }

        private void btnSobre_Clicked(object sender, EventArgs e)
        {
            DisplayAlert("Sobre", "Aplicativo desenvolvido por Fabrício Desbessel", "OK");
        }

        private void btnLimpar_Clicked(object sender, EventArgs e)
        {
            txtValor1.Text= "";
            txtValor2.Text= ""; 
            lblResultado.Text= "";
        }
    }
}
