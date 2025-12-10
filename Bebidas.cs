namespace Senai_1012
{
    public class Bebidas
    {
          public string Nome { get; set; }

        public double Preco { get; set; }

        public int Quantidade { get; set; }
        public double ValorBebidas()
        {
            double calculo = Preco * Quantidade;

            return calculo;
        }
        public void Resultado()
        {
            Console.WriteLine($" O produto {Nome} \n tem o valor de {Preco} \n o valor total a pagar é {ValorBebidas()}");
        }
    }
}