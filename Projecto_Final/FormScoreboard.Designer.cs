namespace Projecto_Final
{
    partial class FormScoreboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormScoreboard));
            this.listBoxRankings = new System.Windows.Forms.ListBox();
            this.btnVoltar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBoxRankings
            // 
            this.listBoxRankings.BackColor = System.Drawing.Color.Navy;
            this.listBoxRankings.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxRankings.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.listBoxRankings.FormattingEnabled = true;
            this.listBoxRankings.ItemHeight = 28;
            this.listBoxRankings.Location = new System.Drawing.Point(240, 162);
            this.listBoxRankings.Name = "listBoxRankings";
            this.listBoxRankings.Size = new System.Drawing.Size(762, 368);
            this.listBoxRankings.TabIndex = 1;
            this.listBoxRankings.SelectedIndexChanged += new System.EventHandler(this.listBoxRankings_SelectedIndexChanged);
            // 
            // btnVoltar
            // 
            this.btnVoltar.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnVoltar.Font = new System.Drawing.Font("Segoe UI Variable Display", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVoltar.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnVoltar.Location = new System.Drawing.Point(444, 576);
            this.btnVoltar.Name = "btnVoltar";
            this.btnVoltar.Size = new System.Drawing.Size(273, 84);
            this.btnVoltar.TabIndex = 2;
            this.btnVoltar.Text = "Voltar ao Menu";
            this.btnVoltar.UseVisualStyleBackColor = false;
            this.btnVoltar.Click += new System.EventHandler(this.btnVoltar_Click_1);
            // 
            // FormScoreboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1189, 672);
            this.Controls.Add(this.btnVoltar);
            this.Controls.Add(this.listBoxRankings);
            this.DoubleBuffered = true;
            this.Name = "FormScoreboard";
            this.Text = "FormScoreboard";
            this.Load += new System.EventHandler(this.FormScoreboard_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ListBox listBoxRankings;
        private System.Windows.Forms.Button btnVoltar;
    }
}