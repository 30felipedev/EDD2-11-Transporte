using System;
using System.Collections.Generic;
using System.Linq;
using static projTransporte.Entrada;

namespace projTransporte
{
    internal class Jornada
    {
        public List<Veiculo> Frota { get; } = new List<Veiculo>();
        public List<Garagem> Garagens { get; } = new List<Garagem>();
        public List<Viagem> Viagens { get; } = new List<Viagem>();
        public bool Ativa { get; private set; }
        public Jornada(int capacidade)
        {
            adicionarGaragem("Congonhas"); adicionarGaragem("Guarulhos");
            for (int i = 1; i <= 8; i++) adicionarVeiculo(i, capacidade);
        }
        public bool adicionarVeiculo(int id, int capacidade)
        {
            if (Ativa || capacidade <= 0 || Frota.Any(v => v.Id == id)) return false;
            Frota.Add(new Veiculo(id, capacidade)); return true;
        }
        public bool adicionarGaragem(string nome)
        {
            if (Ativa || Garagens.Any(g => g.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase))) return false;
            Garagens.Add(new Garagem(Garagens.Count + 1, nome)); return true;
        }
        public bool iniciar()
        {
            if (Ativa) return false;
            for (int i = 0; i < Frota.Count; i++) Garagens[i % Garagens.Count].Veiculos.Push(Frota[i]);
            Ativa = true; return true;
        }
        public bool liberar(int origem, int destino)
        {
            Garagem a = Garagens.Find(g => g.Id == origem), b = Garagens.Find(g => g.Id == destino);
            if (!Ativa || a == null || b == null || a == b || a.Veiculos.Count == 0) return false;
            Veiculo v = a.Veiculos.Pop(); b.Veiculos.Push(v); Viagens.Add(new Viagem(v, a, b)); return true;
        }
        public List<Viagem> pesquisar(int origem, int destino)
        {
            return Viagens.FindAll(v => v.Origem.Id == origem && v.Destino.Id == destino);
        }
        public string encerrar()
        {
            if (!Ativa) return "Jornada não iniciada.";
            string relatorio = "";
            foreach (Veiculo v in Frota) relatorio += "Van " + v.Id + ": " + Viagens.Where(x => x.Van == v).Sum(x => (long)x.Van.Capacidade) + " passageiros\n";
            foreach (Garagem g in Garagens) g.Veiculos.Clear();
            Viagens.Clear(); Ativa = false; return relatorio;
        }
    }

}
