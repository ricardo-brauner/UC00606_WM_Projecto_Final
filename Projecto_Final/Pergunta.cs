using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projecto_Final
{
    public class Pergunta
    {
        // Guardam a categoria e o nível 
        public string Categoria { get; set; }
        public int Nivel { get; set; }

        // Mapeia as etiquetas do XML
        public int Id { get; set; }
        public string Texto { get; set; }
        public List<string> Respostas { get; set; }
        public int RespostaCorretaIndex { get; set; }

        // Garante que a lista de opções é criada na memória
        public Pergunta()
        {
            Respostas = new List<string>();
        }

    }
}
