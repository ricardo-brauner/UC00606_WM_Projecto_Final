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
    public partial class Form3 : Form
    {
        public FormSelecao FormSelecaoOriginal;
        public int NivelAtual = 1;

        public List<Pergunta> perguntasDoJogo = new List<Pergunta>();
        int perguntaAtualIndex = 0;
        int acertos = 0;

        // Acyumular pontos em tempo real a cada clique correto!
        int pontuacaoTotalAcumulada = 0;

        public Form3()
        {
            InitializeComponent();
        }

        private void FormJogo_Load(object sender, EventArgs e)
        {
            MostrarPergunta();
        }

        private void MostrarPergunta()
        {
            lbl_nivel.Text = "Nível: " + NivelAtual;
            lbl_score.Text = "Score: " + acertos + "/5";

            if (perguntaAtualIndex < perguntasDoJogo.Count)
            {
                Pergunta p = perguntasDoJogo[perguntaAtualIndex];

                lbl_pergunta.Text = p.Texto;
                btn_opcao1.Text = p.Respostas[0];
                btn_opcao2.Text = p.Respostas[1];
                btn_opcao3.Text = p.Respostas[2];
                btn_opcao4.Text = p.Respostas[3];
            }
            else
            {
                if (acertos >= 4)
                {
                    if (NivelAtual < 3)
                    {
                        MessageBox.Show("Parabéns! Você passou para o nível " + (NivelAtual + 1) + "!");
                        AvancarDeNivel();
                    }
                    else
                    {
                        MessageBox.Show("PARABÉNS! VOCÊ GANHOU O JOGO!");
                        GuardarPontuacaoNoRanking(pontuacaoTotalAcumulada + 500); 
                        VoltarParaSelecao();
                    }
                }
                else
                {
                    MessageBox.Show("Fim de Jogo! Você só acertou " + acertos + "/5 perguntas neste nível.");
                    GuardarPontuacaoNoRanking(pontuacaoTotalAcumulada); 
                    VoltarParaSelecao();
                }
            }
        }

        private void AvancarDeNivel()
        {
            NivelAtual++;
            perguntaAtualIndex = 0;
            acertos = 0;

            string categoriaAtual = "Desporto";
            if (perguntasDoJogo.Count > 0)
            {
                categoriaAtual = perguntasDoJogo[0].Categoria;
            }

            List<Pergunta> perguntasFiltradas = new List<Pergunta>();

           bool ehModoMix = perguntasDoJogo.Select(p => p.Categoria).Distinct().Count() > 1;

            foreach (Pergunta p in FormSelecaoOriginal.ListaGlobalPerguntas)
            {
                if (ehModoMix)
                {
                    
                    if (p.Nivel == NivelAtual)
                    {
                        perguntasFiltradas.Add(p);
                    }
                }
                else
                {
                    
                    if (p.Categoria == categoriaAtual && p.Nivel == NivelAtual)
                    {
                        perguntasFiltradas.Add(p);
                    }
                }
            }

            Random rand = new Random();
            perguntasDoJogo = new List<Pergunta>();
            while (perguntasDoJogo.Count < 5 && perguntasFiltradas.Count > 0)
            {
                int indexAleatorio = rand.Next(0, perguntasFiltradas.Count);
                perguntasDoJogo.Add(perguntasFiltradas[indexAleatorio]);
                perguntasFiltradas.RemoveAt(indexAleatorio);
            }

            MostrarPergunta();
        }

        private void GuardarPontuacaoNoRanking(int pontosFinais)
        {
            try
            {
                string caminhoXml = "scoreboard.xml";

                // Se o ficheiro xml não existir na pasta, cria-o com a estrutura inicial correta
                if (!File.Exists(caminhoXml))
                {
                    File.WriteAllText(caminhoXml, "<?xml version=\"1.0\" encoding=\"utf-8\" ?>\n<Scoreboard>\n</Scoreboard>");
                }

                // Carrega o documento XML do Scoreboard
                XmlDocument doc = new XmlDocument();
                doc.Load(caminhoXml);
               
                XmlElement novoJogador = doc.CreateElement("jogador");

                XmlElement nome = doc.CreateElement("nome");
                nome.InnerText = "Jogador"; 
                novoJogador.AppendChild(nome);

                XmlElement pontos = doc.CreateElement("pontos");
                pontos.InnerText = pontosFinais.ToString();
                novoJogador.AppendChild(pontos);

                XmlElement data = doc.CreateElement("data");
                data.InnerText = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                novoJogador.AppendChild(data);

               doc.DocumentElement.AppendChild(novoJogador);

                // Grava as alterações no ficheiro
                doc.Save(caminhoXml);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar o Scoreboard: " + ex.Message);
            }
        }

        private void VoltarParaSelecao()
        {
            FormSelecao selecao = new FormSelecao();
            selecao.StartPosition = FormStartPosition.Manual;
            selecao.Location = this.Location;
            selecao.Show();
            this.Close();
        }
       
        private void btn_opcao1_Click(object sender, EventArgs e)
        {
            if (perguntasDoJogo[perguntaAtualIndex].RespostaCorretaIndex == 0)
            {
                acertos++;
                pontuacaoTotalAcumulada += 100;
            }
            perguntaAtualIndex++;
            MostrarPergunta();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void btn_opcao2_Click_1(object sender, EventArgs e)
        {
            if (perguntasDoJogo[perguntaAtualIndex].RespostaCorretaIndex == 1)
            {
                acertos++;
                pontuacaoTotalAcumulada += 100;
            }
            perguntaAtualIndex++;
            MostrarPergunta();
        }

        private void btn_opcao3_Click_1(object sender, EventArgs e)
        {
            if (perguntasDoJogo[perguntaAtualIndex].RespostaCorretaIndex == 2)
            {
                acertos++;
                pontuacaoTotalAcumulada += 100;
            }
            perguntaAtualIndex++;
            MostrarPergunta();
        }

        private void btn_opcao4_Click_1(object sender, EventArgs e)
        {
            if (perguntasDoJogo[perguntaAtualIndex].RespostaCorretaIndex == 3)
            {
                acertos++;
                pontuacaoTotalAcumulada += 100;
            }
            perguntaAtualIndex++;
            MostrarPergunta();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            GuardarPontuacaoNoRanking(pontuacaoTotalAcumulada);

            FormSelecao selecao = new FormSelecao();
            selecao.StartPosition = FormStartPosition.Manual;
            selecao.Location = this.Location;
            selecao.Show();
            this.Close();
        }
    }
}