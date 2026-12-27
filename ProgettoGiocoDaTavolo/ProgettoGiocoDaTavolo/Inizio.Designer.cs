namespace ProgettoGiocoDaTavolo
{
    partial class Inizio
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Inizio));
            label1 = new Label();
            label2 = new Label();
            pnl_nGiocatori = new Panel();
            btn_4 = new Button();
            btn_2 = new Button();
            btn_3 = new Button();
            lbl_nGiocatori = new Label();
            btn_inizia = new Button();
            pnl_nGiocatori.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(550, 317);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(550, 373);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 3;
            // 
            // pnl_nGiocatori
            // 
            pnl_nGiocatori.BackColor = Color.Transparent;
            pnl_nGiocatori.BackgroundImage = (Image)resources.GetObject("pnl_nGiocatori.BackgroundImage");
            pnl_nGiocatori.BackgroundImageLayout = ImageLayout.Stretch;
            pnl_nGiocatori.Controls.Add(btn_4);
            pnl_nGiocatori.Controls.Add(btn_2);
            pnl_nGiocatori.Controls.Add(btn_3);
            pnl_nGiocatori.Controls.Add(lbl_nGiocatori);
            pnl_nGiocatori.Location = new Point(602, 259);
            pnl_nGiocatori.Name = "pnl_nGiocatori";
            pnl_nGiocatori.Size = new Size(300, 150);
            pnl_nGiocatori.TabIndex = 4;
            // 
            // btn_4
            // 
            btn_4.BackColor = Color.SandyBrown;
            btn_4.Cursor = Cursors.Hand;
            btn_4.FlatStyle = FlatStyle.Flat;
            btn_4.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_4.ForeColor = Color.Black;
            btn_4.Location = new Point(209, 61);
            btn_4.Name = "btn_4";
            btn_4.Size = new Size(77, 69);
            btn_4.TabIndex = 11;
            btn_4.Text = "4";
            btn_4.UseVisualStyleBackColor = false;
            btn_4.Click += btn_4_Click_1;
            // 
            // btn_2
            // 
            btn_2.BackColor = Color.SandyBrown;
            btn_2.Cursor = Cursors.Hand;
            btn_2.FlatStyle = FlatStyle.Flat;
            btn_2.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_2.ForeColor = Color.Black;
            btn_2.Location = new Point(20, 61);
            btn_2.Name = "btn_2";
            btn_2.Size = new Size(77, 69);
            btn_2.TabIndex = 9;
            btn_2.Text = "2";
            btn_2.UseVisualStyleBackColor = false;
            btn_2.Click += btn_2_Click_1;
            // 
            // btn_3
            // 
            btn_3.BackColor = Color.SandyBrown;
            btn_3.Cursor = Cursors.Hand;
            btn_3.FlatStyle = FlatStyle.Flat;
            btn_3.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_3.ForeColor = Color.Black;
            btn_3.Location = new Point(115, 61);
            btn_3.Name = "btn_3";
            btn_3.Size = new Size(77, 69);
            btn_3.TabIndex = 10;
            btn_3.Text = "3";
            btn_3.UseVisualStyleBackColor = false;
            btn_3.Click += btn_3_Click_1;
            // 
            // lbl_nGiocatori
            // 
            lbl_nGiocatori.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_nGiocatori.ForeColor = Color.White;
            lbl_nGiocatori.Location = new Point(0, 24);
            lbl_nGiocatori.Name = "lbl_nGiocatori";
            lbl_nGiocatori.Size = new Size(300, 34);
            lbl_nGiocatori.TabIndex = 5;
            lbl_nGiocatori.Text = "Quanti giocatori?";
            lbl_nGiocatori.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btn_inizia
            // 
            btn_inizia.BackColor = Color.SandyBrown;
            btn_inizia.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_inizia.Location = new Point(678, 438);
            btn_inizia.Margin = new Padding(3, 4, 3, 4);
            btn_inizia.Name = "btn_inizia";
            btn_inizia.Size = new Size(171, 81);
            btn_inizia.TabIndex = 0;
            btn_inizia.Text = "INIZIA";
            btn_inizia.UseVisualStyleBackColor = false;
            btn_inizia.Click += btn_inizia_Click;
            // 
            // Inizio
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Corsa_dei_Cavalli_al_Tramonto;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(914, 600);
            Controls.Add(btn_inizia);
            Controls.Add(pnl_nGiocatori);
            Controls.Add(label2);
            Controls.Add(label1);
            DoubleBuffered = true;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Inizio";
            Text = "Form1";
            pnl_nGiocatori.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label label2;
        private Panel pnl_nGiocatori;
        private Button btn_2;
        private Label lbl_nGiocatori;
        private Button btn_3;
        private Button btn_4;
        private Button btn_inizia;
    }
}
