using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Aula2 {
    public class Lampada {
        private bool acesa = false;
        public float potencia { get; set; }

        public void acender() {
            acesa = true;
        }

        public void apagar() {
            acesa = false;
        }

        public void informarSituacao() {
            Console.WriteLine($"A luz está { (acesa ? "acesa" : "apagada") }.");
        }

        public void informarPotencia() {
            Console.WriteLine($"A potência da lampada é {potencia}W.");
        }
    }
}
