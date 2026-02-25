namespace OOP_Aula2 {
    internal class Program {
        static void Main(string[] args) {
            Console.WriteLine("=== TESTES ===\n1. Pessoa\n2. Lampada\n3. Data");
            Console.Write("Escreva: ");
            int opt = Convert.ToInt32(Console.ReadLine());

            Console.Clear();
            Console.WriteLine("Teste Rodando:");
            switch (opt) {
                case 1:
                    PessoaTeste teste_pessoa = new PessoaTeste();
                    teste_pessoa.Testar();
                    break;
                case 2:
                    LampadaTeste teste_lampada = new LampadaTeste();
                    teste_lampada.Testar();
                    break;
                case 3:
                    DataTeste teste_data = new DataTeste();
                    teste_data.Testar();
                    break;
                default:
                    Console.WriteLine("Selecione uma opção válida!");
                    break;
            }
        }
    }
}