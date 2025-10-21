// See https://aka.ms/new-console-template for more information

using RelacionamentoClasses;

// Motorista
Motorista airton = new Motorista();
Motorista schumacher = new Motorista();
Motorista massa = new Motorista();

// Carro
Carro ferrari = new Carro();
Carro mercedes = new Carro();
Carro fusca = new Carro();

airton.Dirigir(ferrari);
airton.Dirigir(fusca);
schumacher.Dirigir(mercedes);
massa.Dirigir(fusca);

massa.Saldo = 50000;
massa.Comprar();
massa.Dirigir();

Console.WriteLine("Hello, World!");


