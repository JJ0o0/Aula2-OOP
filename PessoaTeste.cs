using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Aula2 {
    internal class PessoaTeste {
        public void Testar() {
            Pessoa pessoa = new Pessoa();
            pessoa.nome = "João";
            pessoa.idade = 17;

            pessoa.dizerONome();
            pessoa.dizerAIdade();
            pessoa.fazerAniversario();
            pessoa.dizerAIdade();
        }
    }
}
