namespace ProgettoGiocoDaTavolo
{
    partial class FormPedine
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnl_sceltaPedine = new Panel();
            pct_cavalloBlu = new PictureBox();
            pct_cavalloRosso = new PictureBox();
            pct_cavalloVerde = new PictureBox();
            pct_cavalloGiallo = new PictureBox();
            lbl_nGiocatori = new Label();
            lbl_sceltaPedine = new Label();
            pnl_sceltaPedine.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pct_cavalloBlu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pct_cavalloRosso).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pct_cavalloVerde).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pct_cavalloGiallo).BeginInit();
            SuspendLayout();
            // 
            // pnl_sceltaPedine
            // 
            pnl_sceltaPedine.BackColor = Color.Transparent;
            pnl_sceltaPedine.BackgroundImage = Properties.Resources.pannello_scelta1;
            pnl_sceltaPedine.BackgroundImageLayout = ImageLayout.Stretch;
            pnl_sceltaPedine.Controls.Add(pct_cavalloBlu);
            pnl_sceltaPedine.Controls.Add(pct_cavalloRosso);
            pnl_sceltaPedine.Controls.Add(pct_cavalloVerde);
            pnl_sceltaPedine.Controls.Add(pct_cavalloGiallo);
            pnl_sceltaPedine.Controls.Add(lbl_nGiocatori);
            pnl_sceltaPedine.Controls.Add(lbl_sceltaPedine);
            pnl_sceltaPedine.Location = new Point(134, 65);
            pnl_sceltaPedine.Name = "pnl_sceltaPedine";
            pnl_sceltaPedine.Size = new Size(596, 395);
            pnl_sceltaPedine.TabIndex = 0;
            // 
            // pct_cavalloBlu
            // 
            pct_cavalloBlu.BackgroundImage = Properties.Resources.cavallo_blu;
            pct_cavalloBlu.BackgroundImageLayout = ImageLayout.Stretch;
            pct_cavalloBlu.Location = new Point(157, 129);
            pct_cavalloBlu.Name = "pct_cavalloBlu";
            pct_cavalloBlu.Size = new Size(125, 139);
            pct_cavalloBlu.TabIndex = 1;
            pct_cavalloBlu.TabStop = false;
            pct_cavalloBlu.Click += pct_cavalloBlu_Click_1;
            // 
            // pct_cavalloRosso
            // 
            pct_cavalloRosso.BackgroundImage = Properties.Resources.cavallo_rosso;
            pct_cavalloRosso.BackgroundImageLayout = ImageLayout.Stretch;
            pct_cavalloRosso.Location = new Point(14, 129);
            pct_cavalloRosso.Name = "pct_cavalloRosso";
            pct_cavalloRosso.Size = new Size(125, 139);
            pct_cavalloRosso.TabIndex = 2;
            pct_cavalloRosso.TabStop = false;
            pct_cavalloRosso.Click += pct_cavalloRosso_Click_1;
            // 
            // pct_cavalloVerde
            // 
            pct_cavalloVerde.BackgroundImage = Properties.Resources.cavallo_verde;
            pct_cavalloVerde.BackgroundImageLayout = ImageLayout.Stretch;
            pct_cavalloVerde.Location = new Point(304, 129);
            pct_cavalloVerde.Name = "pct_cavalloVerde";
            pct_cavalloVerde.Size = new Size(125, 139);
            pct_cavalloVerde.TabIndex = 3;
            pct_cavalloVerde.TabStop = false;
            pct_cavalloVerde.Click += pct_cavalloVerde_Click_1;
            // 
            // pct_cavalloGiallo
            // 
            pct_cavalloGiallo.BackgroundImage = Properties.Resources.cavallo_giallo;
            pct_cavalloGiallo.BackgroundImageLayout = ImageLayout.Stretch;
            pct_cavalloGiallo.Location = new Point(445, 129);
            pct_cavalloGiallo.Name = "pct_cavalloGiallo";
            pct_cavalloGiallo.Size = new Size(125, 139);
            pct_cavalloGiallo.TabIndex = 4;
            pct_cavalloGiallo.TabStop = false;
            pct_cavalloGiallo.Click += pct_cavalloGiallo_Click_1;
            // 
            // lbl_nGiocatori
            // 
            lbl_nGiocatori.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_nGiocatori.ForeColor = Color.Gold;
            lbl_nGiocatori.Location = new Point(143, 311);
            lbl_nGiocatori.Name = "lbl_nGiocatori";
            lbl_nGiocatori.Size = new Size(297, 42);
            lbl_nGiocatori.TabIndex = 7;
            lbl_nGiocatori.Text = "Giocatori; 2";
            lbl_nGiocatori.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl_sceltaPedine
            // 
            lbl_sceltaPedine.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_sceltaPedine.ForeColor = Color.Gold;
            lbl_sceltaPedine.Location = new Point(143, 17);
            lbl_sceltaPedine.Name = "lbl_sceltaPedine";
            lbl_sceltaPedine.Size = new Size(297, 42);
            lbl_sceltaPedine.TabIndex = 6;
            lbl_sceltaPedine.Text = "Giocatore 1, scegli la tua pedina";
            lbl_sceltaPedine.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FormPedine
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Corsa_dei_Cavalli_al_Tramonto;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(914, 600);
            Controls.Add(pnl_sceltaPedine);
            DoubleBuffered = true;
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormPedine";
            Text = "FormPedine";
            pnl_sceltaPedine.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pct_cavalloBlu).EndInit();
            ((System.ComponentModel.ISupportInitialize)pct_cavalloRosso).EndInit();
            ((System.ComponentModel.ISupportInitialize)pct_cavalloVerde).EndInit();
            ((System.ComponentModel.ISupportInitialize)pct_cavalloGiallo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl_sceltaPedine;
        private Label lbl_sceltaPedine;
        private Label lbl_nGiocatori;
        private PictureBox pct_cavalloBlu;
        private PictureBox pct_cavalloRosso;
        private PictureBox pct_cavalloVerde;
        private PictureBox pct_cavalloGiallo;
    }
}