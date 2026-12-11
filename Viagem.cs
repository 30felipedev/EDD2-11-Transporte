using System;
using System.Collections.Generic;
using System.Linq;
using static projTransporte.Entrada;

namespace projTransporte
{
    internal class Viagem
    {
        public Veiculo Van { get; private set; }
        public Garagem Origem { get; private set; }
        public Garagem Destino { get; private set; }
        public Viagem(Veiculo van, Garagem origem, Garagem destino) { Van = van; Origem = origem; Destino = destino; }
        public override string ToString() { return Origem + " para " + Destino + " | " + Van; }
    }

}
