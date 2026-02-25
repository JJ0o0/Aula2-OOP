using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Aula2 {
    public class LampadaTeste {
        public void Testar() {
            Lampada lampada = new Lampada();
            lampada.potencia = 5;

            lampada.acender();
            lampada.informarSituacao();
            lampada.apagar();
            lampada.informarSituacao();
            lampada.informarPotencia();
        }
    }
}
