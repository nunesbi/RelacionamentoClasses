using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RelacionamentoClasses
{
    internal class Motorista
    {
        int id;
        string habilitacao;
        string nome;
        string idade;

        Carro meuCarro;

        public int Saldo { get; set; }

        public void Dirigir(Carro Umcarro) {
             Umcarro.Id = 8;
        }
        
        public void Dirigir() { 
            meuCarro.Id = 9;
        }

        public void Comprar(Carro carro)
        {
            if (this.Saldo >= 20000)
            {
                Carro carro = new Carro();
                carro.Modelo = "Palio";
                meuCarro = carro;

            }
            else if (this.Saldo > 20000 && this.Saldo <= 50000)
            {
                Carro carro = new Carro();
                carro.Modelo = "Sandeiro";
                meuCarro = carro;

            }
            else if (this.Saldo > 50000 && this.Saldo <= 90000)
            {
                Carro carro = new Carro();
                carro.Modelo = "Mercedes";
                meuCarro = carro;

            }
            else
            {
                Carro carro = new Carro();
                Carro.Modelo = "BMW";
                meuCarro = carro;

            }

        }
    }
}
