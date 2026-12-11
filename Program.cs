using System;
using System.Collections.Generic;
using System.Linq;
using static projTransporte.Entrada;

namespace projTransporte
{
    internal class Program
    {
        static void Main()
        {
            Jornada j = null; while (j == null) { try { j = new Jornada(numero("Lugares por van da frota inicial")); } catch (ArgumentException e) { Console.WriteLine(e.Message); } catch (System.IO.EndOfStreamException) { return; } }
            while (true)
            {
                Console.WriteLine("\n1 Veículo  2 Garagem  3 Iniciar  4 Encerrar  5 Liberar viagem\n6 Estoque da garagem  7 Total de viagens  8 Listar viagens  9 Passageiros  |  0 Sair");
                try
                {
                    string op = ler("Opção"); if (op == "0") break;
                    if (j.Ativa && (op == "1" || op == "2")) { Console.WriteLine("Encerre a jornada antes de cadastrar."); continue; }
                    switch (op)
                    {
                        case "1": resultado(j.adicionarVeiculo(numero("Veículo"), numero("Lugares"))); break;
                        case "2": resultado(j.adicionarGaragem(ler("Garagem"))); break;
                        case "3": resultado(j.iniciar()); break;
                        case "4": Console.WriteLine(j.encerrar()); break;
                        case "5":
                        case "6":
                        case "7":
                        case "8":
                        case "9":
                            foreach (Garagem g in j.Garagens) Console.WriteLine(g);
                            int a = numero("Origem");
                            Garagem garagem = j.Garagens.Find(g => g.Id == a);
                            if (garagem == null) throw new ArgumentException("Garagem inexistente.");
                            if (op == "6")
                            {
                                foreach (Veiculo v in garagem.Veiculos) Console.WriteLine(v);
                                Console.WriteLine("{0} veículos | {1} lugares", garagem.Veiculos.Count, garagem.Veiculos.Sum(v => (long)v.Capacidade)); break;
                            }
                            int b = numero("Destino");
                            if (a == b || !j.Garagens.Any(g => g.Id == b)) throw new ArgumentException("Destino inválido.");
                            if (op == "5") { resultado(j.liberar(a, b)); break; }
                            List<Viagem> viagens = j.pesquisar(a, b);
                            if (op == "7") Console.WriteLine(viagens.Count + " viagens");
                            if (op == "8") foreach (Viagem viagem in viagens) Console.WriteLine(viagem);
                            if (op == "9") Console.WriteLine(viagens.Sum(v => (long)v.Van.Capacidade) + " passageiros");
                            break;
                        default: Console.WriteLine("Opção inválida."); break;
                    }
                }
                catch (System.IO.EndOfStreamException) { break; }
                catch (ArgumentException e) { Console.WriteLine(e.Message); }
            }
            if (j.Ativa) Console.WriteLine(j.encerrar());
        }
    }

}
