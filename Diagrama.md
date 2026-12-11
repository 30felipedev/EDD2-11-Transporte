```mermaid
classDiagram
    Jornada "1" o-- "8..*" Veiculo : frota
    Jornada "1" o-- "2..*" Garagem : garagens
    Jornada "1" *-- "0..*" Viagem : viagens do dia
    Garagem "0..1" o-- "0..*" Veiculo : pilha
    Viagem --> "1" Veiculo : van
    Viagem --> "1" Garagem : origem
    Viagem --> "1" Garagem : destino
    class Jornada {
        +bool Ativa
        +adicionarVeiculo(id, capacidade) bool
        +adicionarGaragem(nome) bool
        +iniciar() bool
        +liberar(origem, destino) bool
        +pesquisar(origem, destino) List~Viagem~
        +encerrar() string
    }
    class Veiculo {
        +int Id
        +int Capacidade
    }
    class Garagem {
        +int Id
        +string Nome
        +Stack~Veiculo~ Veiculos
    }
```
