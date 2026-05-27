using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml; 

namespace Projecto_Final
{
    public partial class FormScoreboard : Form
    {
        // Nome do ficheiro XML onde guardo as pontuações
        private string caminhoFicheiro = "scoreboard.xml";

        public FormScoreboard()
        {
            InitializeComponent();
        }

        // Evento que roda automaticamente assim que a tela abre
        private void FormScoreboard_Load(object sender, EventArgs e)
        {
            // Garante que a lista começa vazia antes de carregar os dados
            listBoxRankings.Items.Clear();

            // Se o ficheiro XML já existir, lê as pontuações
            if (File.Exists(caminhoFicheiro))
            {
                try
                {
                    XmlDocument doc = new XmlDocument();
                    doc.Load(caminhoFicheiro);

                    // Procura todos os nós <jogador> dentro do XML
                    XmlNodeList listaJogadores = doc.SelectNodes("//jogador");

                    // Criamos uma lista temporária para guardar os dados e podermos ordená-los por pontos
                    List<Tuple<string, int, string>> dadosOrdenados = new List<Tuple<string, int, string>>();

                    foreach (XmlNode node in listaJogadores)
                    {
                        string nome = node["nome"] != null ? node["nome"].InnerText : "Jogador";
                        int pontos = node["pontos"] != null ? int.Parse(node["pontos"].InnerText) : 0;
                        string data = node["data"] != null ? node["data"].InnerText : "";

                        dadosOrdenados.Add(new Tuple<string, int, string>(nome, pontos, data));
                    }

                    // Ordena a lista do que tem MAIS pontos para o que tem MENOS pontos
                    var rankingOrdenado = dadosOrdenados.OrderByDescending(j => j.Item2).ToList();

                    // Mostra os dados ordenados dentro da ListBox
                    int posicao = 1;
                    foreach (var jogador in rankingOrdenado)
                    {
                        listBoxRankings.Items.Add($"{posicao}º - {jogador.Item1} | Pontos: {jogador.Item2} ({jogador.Item3})");
                        posicao++;
                    }

                    // Se o ficheiro existir mas estiver sem nenhum jogador registado ainda
                    if (rankingOrdenado.Count == 0)
                    {
                        listBoxRankings.Items.Add("Ainda não existem pontuações registadas!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao ler o Scoreboard: " + ex.Message);
                }
            }
            else
            {
             
                listBoxRankings.Items.Add("Ainda não existem pontuações registadas!");
            }
        }

       
        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Form1 menuPrincipal = new Form1();
            menuPrincipal.StartPosition = FormStartPosition.Manual;
            menuPrincipal.Location = this.Location;
            menuPrincipal.Show();

            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void btnVoltar_Click_1(object sender, EventArgs e)
        {
            Form1 menuPrincipal = new Form1();
            menuPrincipal.StartPosition = FormStartPosition.Manual;
            menuPrincipal.Location = this.Location;
            menuPrincipal.Show();
            this.Close();
        }

        private void listBoxRankings_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}