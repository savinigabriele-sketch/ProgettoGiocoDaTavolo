namespace ProgettoGiocoDaTavolo
{
    public partial class Inizio : Form
    {
        int numeroGiocatori = 0;
        public Inizio()
        {
            InitializeComponent();
        }



        private void btn_2_Click_1(object sender, EventArgs e)
        {
            numeroGiocatori = 2;
        }

        private void btn_3_Click_1(object sender, EventArgs e)
        {
            numeroGiocatori = 3;
        }

        private void btn_4_Click_1(object sender, EventArgs e)
        {
            numeroGiocatori = 4;
        }

        private void btn_inizia_Click(object sender, EventArgs e)
        {
            if (numeroGiocatori == 0)
            {
                MessageBox.Show("Scegli prima quanti giocatori (2, 3 o 4)!");
                return;
            }

            FormPedine f2 = new FormPedine(numeroGiocatori);
            f2.Show();
            this.Hide();
        }

       
    }
}
