namespace Exercicio2
{
    public class Notas
    {
        private List<double> notas = new List<double>();

        public Notas(List<double> notas)
        {
            this.notas = notas;
        }

        public double CalcularMedia()
        {
            return notas.Average();
        }

        public string ObterResultadoIndividual(double nota)
        {
            foreach (double n in notas)
            {
                if (n == nota)
                {
                    return nota >= 7 ? "Aprovado" : "Reprovado";
                }
            }
            return "Indefinido";
        }

        public List<double> ObterNotasAprovadas()
        {
            List<double> notasAprovadas = new List<double>();
            
            foreach (double nota in notas)
            {
                if (nota >= 7)
                {
                    notasAprovadas.Add(nota);
                }
            }
            return notasAprovadas;
        }

        public List<double> ObterNotasReprovadas()
        {
            List<double> notasReprovadas = new List<double>();
            
            foreach (double nota in notas)
            {
                if (nota < 7)
                {
                    notasReprovadas.Add(nota);
                }
            }
            return notasReprovadas;
        }


    }

    static class Program
    {
        static void Main(string[] args)
        {

            var notas = new List<double> {};
            var notasObj = new Notas(notas);

            Console.WriteLine("Digite as notas dos alunos (digite 'fim' ou aperte Enter para encerrar):");
            while (true)
            {
                string? input = Console.ReadLine();
                    if (input != null)
                    {
                        if (input?.ToLower() == "fim" || string.IsNullOrWhiteSpace(input))
                        {
                            break;
                        }

                        if (double.TryParse(input, out double nota))
                            if (nota >= 0 && nota <= 10)
                        
                                {
                                    notas.Add(nota);
                                }
                            else
                            {
                                Console.WriteLine("Nota inválida. Digite uma nota entre 0 e 10.");
                            }
                        else
                        {
                            Console.WriteLine("Entrada inválida. Digite uma nota válida ou 'fim' para encerrar.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("A lista de notas está vazia. Digite pelo menos uma nota antes de encerrar.");
                        break;
                    }
            }
            if (notas.Count == 0)
            {
                Console.WriteLine("Nenhuma nota foi inserida. O programa será encerrado.");
                return;
            }
            else
            {

            notasObj.CalcularMedia();
            Console.WriteLine($"Média das notas: {notasObj.CalcularMedia():F2}");
            Console.WriteLine("Notas aprovadas:");
            
            foreach (double nota in notasObj.ObterNotasAprovadas())
            {
                Console.WriteLine($" - {nota}");
                   
            }
            Console.WriteLine($"Total de notas aprovadas: {notasObj.ObterNotasAprovadas().Count}");
            Console.WriteLine("Notas reprovadas:");
            
            foreach (double nota in notasObj.ObterNotasReprovadas())
            {
                Console.WriteLine($" - {nota}");
                
            }
            Console.WriteLine($"Total de notas reprovadas: {notasObj.ObterNotasReprovadas().Count}");

            Console.WriteLine("Lista de notas inseridas:");
            foreach (double nota in notas)
            {
                Console.WriteLine($" - {nota}");
            }
        }
        }
    }

}

