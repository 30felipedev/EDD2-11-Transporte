using System;
using System.Collections.Generic;
using System.Linq;
using static projTransporte.Entrada;

namespace projTransporte
{
    internal class Garagem
    {
        public int Id { get; private set; }
        public string Nome { get; private set; }
        public Stack<Veiculo> Veiculos { get; } = new Stack<Veiculo>();
        public Garagem(int id, string nome) { Id = id; Nome = nome; }
        public override string ToString() { return Id + " - " + Nome; }
    }

}
