using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Aula2 {
    public class Pessoa {
        public string nome { get; set; }
        public int idade { get; set; }

        public void dizerONome() {
            Console.WriteLine($"Olá, meu nome é {nome}.");
        }

        public void dizerAIdade() {
            Console.WriteLine($"Olá, eu tenho {idade} anos.");
        }

        public void fazerAniversario() {
            idade++;
        }
    }
}
