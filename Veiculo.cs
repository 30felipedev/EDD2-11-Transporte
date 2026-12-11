using System;
using System.Collections.Generic;
using System.Linq;
using static projTransporte.Entrada;

namespace projTransporte
{
    internal class Veiculo
    {
        public int Id { get; private set; }
        public int Capacidade { get; private set; }
        public Veiculo(int id, int capacidade) { Id = id; Capacidade = capacidade; }
        public override string ToString() { return "Van " + Id + " | " + Capacidade + " lugares"; }
    }

}
