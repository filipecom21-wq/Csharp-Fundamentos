

namespace Aula


{
    public class No
    {
        public int Valor { get; set; }
        public No? Proximo { get; set; }

        public No(int valor)
        {
            Valor = valor;
            Proximo = null;
        }

    }


    public class ListaEncadeada
    {
        private No? Inicio;

        public void Adicionar(int valor)
        {
            No novoNo = new No(valor);
            
            if (Inicio == null)
            {
                Inicio = novoNo;
            }

            else
            {
                No noAtual = Inicio;

                while(noAtual.Proximo != null)
                {
                    noAtual = noAtual.Proximo;  
                }
                noAtual.Proximo = novoNo;
            }
            
        }

        public void AdicionarPrimeiro(int valor)
        {
            No novoNo = new No(valor);

            novoNo.Proximo = Inicio;
            Inicio = novoNo;
        }

        public void MostrarConsole()
        {
            No? noAtual = Inicio;

            while(noAtual != null)
            {
                Console.WriteLine(noAtual.Valor + " ");
                noAtual = noAtual.Proximo;
            }
            Console.WriteLine();
        }
    }

    public class Program
    {
         static void Main(string[] args)
        {
            ListaEncadeada lista = new ListaEncadeada();
            lista.Adicionar(10);
            lista.Adicionar(20);
            lista.Adicionar(30);
            lista.AdicionarPrimeiro(5);
            lista.MostrarConsole();


        }

         

    }
        

        
        

}
        



