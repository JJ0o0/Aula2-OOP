using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Aula2 {
    public class DataTeste {
        public void Testar() {
            Data data = new Data();
            data.dia = 25;
            data.mes = 02;
            data.ano = 2026;

            data.escreverAData();
            data.escreverOMes();
            data.verificarAnoBissexto();

            data.ano = 2000;

            data.verificarAnoBissexto();
            data.quantoFaltaProFimDoAno();

            data.ano = 2027;

            data.quantoFaltaProFimDoAno();
        }
    }
}
