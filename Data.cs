using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Aula2 {
    public class Data {
        private string[] MESES_EXTENSO = { 
            "Janeiro",
            "Fevereiro",
            "Março",
            "Abril",
            "Maio",
            "Junho",
            "Julho",
            "Agosto",
            "Setembro",
            "Outubro",
            "Novembro",
            "Dezembro"
        };

        public int dia { get; set; }
        public int mes { get; set; }
        public int ano { get; set; }

        public void escreverAData() {
            Console.WriteLine($"{dia}/{mes}/{ano}");
        }

        public void escreverOMes() {
            Console.WriteLine(MESES_EXTENSO[mes - 1]);
        }

        public void verificarAnoBissexto() {
            bool bissexto = (ano % 4 == 0 && ano % 100 != 0) || (ano % 400 == 0);
            Console.WriteLine(bissexto ? "O ano é bissexto." : "O ano não é bissexto.");
        }

        public void quantoFaltaProFimDoAno() {
            DateTime dataAtual = new DateTime(ano, mes, dia);
            DateTime dataFim = new DateTime(ano, 12, 31);
            Console.WriteLine($"Faltam {(dataFim - dataAtual).Days} dias restantes para o fim do ano.");
        }
    }
}
