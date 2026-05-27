using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace Projecto_Final
{
    public partial class FormSelecao : Form
    {
        // Lista global que guarda todas as perguntas lidas do XML
        public List<Pergunta> ListaGlobalPerguntas = new List<Pergunta>();

        public FormSelecao()
        {
            InitializeComponent();
        }

        private void FormSelecao_Load(object sender, EventArgs e)
        {
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.Load("perguntas.xml");

                XmlNodeList nodeList = doc.SelectNodes("//pergunta");

                foreach (XmlNode node in nodeList)
                {
                    XmlElement elemento = node as XmlElement;

                    Pergunta novaPergunta = new Pergunta();

                    novaPergunta.Id = int.Parse(elemento["id"].InnerText);
                    novaPergunta.Texto = elemento["texto"].InnerText;
                    novaPergunta.RespostaCorretaIndex = int.Parse(elemento["respostaCorretaIndex"].InnerText);

                    // Categoria e o Nível na estrutura do XML
                    novaPergunta.Categoria = elemento.ParentNode.ParentNode.Attributes["name"].Value;
                    novaPergunta.Nivel = int.Parse(elemento.ParentNode.Attributes["numero"].Value);

                    // Gurdar as 4 opções de resposta
                    XmlNode respostasNode = elemento["respostas"];
                    foreach (XmlNode resp in respostasNode.ChildNodes)
                    {
                        novaPergunta.Respostas.Add(resp.InnerText);
                    }

                    // Coloca a pergunta pronta na nossa lista global
                    ListaGlobalPerguntas.Add(novaPergunta);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro a ler o XML: " + ex.Message);
            }
        }

        // Função reutilizável que evita repetição de código nos botões
        private void IniciarJogo(string categoria)
        {
            List<Pergunta> perguntasFiltradas = new List<Pergunta>();

            foreach (Pergunta p in ListaGlobalPerguntas)
            {
                // Se categoria for "Mix", pega todas do nível 1
                if (categoria == "Mix")
                {
                    if (p.Nivel == 1)
                        perguntasFiltradas.Add(p);
                }
                else
                {
                    if (p.Categoria == categoria && p.Nivel == 1)
                        perguntasFiltradas.Add(p);
                }
            }

            Random rand = new Random();
            List<Pergunta> cincoDoJogo = new List<Pergunta>();
            while (cincoDoJogo.Count < 5 && perguntasFiltradas.Count > 0)
            {
                int indexAleatorio = rand.Next(0, perguntasFiltradas.Count);
                cincoDoJogo.Add(perguntasFiltradas[indexAleatorio]);
                perguntasFiltradas.RemoveAt(indexAleatorio);
            }

            Form3 ecraJogo = new Form3();
            ecraJogo.perguntasDoJogo = cincoDoJogo;
            ecraJogo.FormSelecaoOriginal = this;
            ecraJogo.NivelAtual = 1;
            ecraJogo.StartPosition = FormStartPosition.Manual;
            ecraJogo.Location = this.Location;
            ecraJogo.Show();
            this.Close();
        }

        private void btn_desporto_Click(object sender, EventArgs e)
        {
            IniciarJogo("Desporto");
        }

        private void btn_historia_Click(object sender, EventArgs e)
        {
            IniciarJogo("História");
        }

        private void btn_cinema_Click(object sender, EventArgs e)
        {
            IniciarJogo("Cinema");
        }

        private void btn_mix_Click(object sender, EventArgs e)
        {
            IniciarJogo("Mix");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form1 menuPrincipal = new Form1();
            menuPrincipal.StartPosition = FormStartPosition.Manual;
            menuPrincipal.Location = this.Location;
            menuPrincipal.Show();
            this.Close();
        }
    }
}