using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ProgettoGiocoDaTavolo
{
    public partial class FormPedine : Form
    {
        int totaleGiocatori;
        int giocatoreAttuale = 1;
        List<string> pedineScelte = new List<string>();

        public FormPedine(int numGiocatori)
        {
            InitializeComponent();

            totaleGiocatori = numGiocatori;

            lbl_nGiocatori.Text = "Giocatori: " + totaleGiocatori;
            lbl_sceltaPedine.Text = "Giocatore 1, scegli la tua pedina";
        }

        private void ScegliPedina(string colore, PictureBox pedinaCliccata)
        {
            // Salva il colore scelto dal giocatore attuale
            pedineScelte.Add(colore);

            // Disabilita e nasconde la pedina già scelta
            pedinaCliccata.Enabled = false;
            pedinaCliccata.Visible = false;

            // Controlla se deve scegliere il giocatore successivo
            if (giocatoreAttuale < totaleGiocatori)
            {
                giocatoreAttuale++;
                lbl_sceltaPedine.Text = "Giocatore " + giocatoreAttuale + ", scegli la tua pedina";
            }
            else
            {
                // Hanno scelto tutti!
                MessageBox.Show("Tutti i giocatori hanno scelto la pedina!");

                // Qui in futuro aprirai la Form della corsa
                // passandogli la lista 'pedineScelte'
            }
        }

        private void pct_cavalloRosso_Click_1(object sender, EventArgs e)
        {
            ScegliPedina("Rosso", pct_cavalloRosso);
        }

        private void pct_cavalloBlu_Click_1(object sender, EventArgs e)
        {
            ScegliPedina("Blu", pct_cavalloBlu);
        }

        private void pct_cavalloVerde_Click_1(object sender, EventArgs e)
        {
            ScegliPedina("Blu", pct_cavalloVerde);
        }

        private void pct_cavalloGiallo_Click_1(object sender, EventArgs e)
        {
            ScegliPedina("Giallo", pct_cavalloGiallo);
        }
    }
}