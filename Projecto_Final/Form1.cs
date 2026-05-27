using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projecto_Final
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

      
        private void btn_inicio_Click(object sender, EventArgs e)
        {
            // Cria a nova instância da janela de seleção de tema do quiz
            FormSelecao temas = new FormSelecao();
            // Mantém a janela fixa na mesma posição 
            temas.StartPosition = FormStartPosition.Manual;
            temas.Location = this.Location;
            this.Hide();
            temas.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btn_ranking_Click(object sender, EventArgs e)
        {
            
            FormScoreboard ecraScore = new FormScoreboard();           
            ecraScore.StartPosition = FormStartPosition.Manual;
            ecraScore.Location = this.Location;
            ecraScore.Show();
            this.Hide(); 
        }

        private void btn_sair_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }
    }
}
