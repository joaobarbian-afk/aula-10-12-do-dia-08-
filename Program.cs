using Senai_1012;


Bebidas bebidas = new Bebidas();
Legumes legumes = new Legumes();
Fruta frutas = new Fruta();
Comida comida = new Comida();

bool repeticao = true;
while (repeticao != false)
{

    Console.WriteLine("\n ////////////OPÇÕES////////// \n escolha uma opção por favor : \n 1 - legumes \n 2 - bebidas \n 3 -  comida \n 4 -  frutas \n 5 - sair ");
    string opcao = Console.ReadLine()!;
    switch (opcao)
    {
        case "1":
            Console.WriteLine("qual o nome do legume ?");
            string nomeL = Console.ReadLine()!;
            legumes.Nome = nomeL;

            Console.WriteLine("qual o valor do legume ?");
            double precoL = int.Parse(Console.ReadLine()!);
            legumes.Preco = precoL;

            Console.WriteLine("qual a quantidade do legume ?");
            int qtdL = int.Parse(Console.ReadLine()!);
            legumes.Quantidade = qtdL;
            legumes.Resultado();
            break;

        case "2":

            Console.WriteLine("qual o nome da bebida ?");
            string nomeB = Console.ReadLine()!;
            bebidas.Nome = nomeB;

            Console.WriteLine("qual o valor da bebida ?");
            double precoB = double.Parse(Console.ReadLine()!);
            bebidas.Preco = precoB;

            Console.WriteLine("qual a quantidade da bebida ?");
            int qtdB = int.Parse(Console.ReadLine()!);
            bebidas.Quantidade = qtdB;
            bebidas.Resultado();
            break;

        case "3":

            Console.WriteLine("qual o nome da comida ?");
            string nomeC = Console.ReadLine()!;
            comida.Nome = nomeC;

            Console.WriteLine("qual o valor da comida ?");
            double precoC = double.Parse(Console.ReadLine()!);
            comida.Preco = precoC;

            Console.WriteLine("qual a quantidade da comida ?");
            int qtdC = int.Parse(Console.ReadLine()!);
            comida.Quantidade = qtdC;
            comida.Resultado();
            break;

        case "4":

            Console.WriteLine("qual o nome da fruta ?");
            string nomeF = Console.ReadLine()!;
            frutas.Nome = nomeF;

            Console.WriteLine("qual o valor da fruta ?");
            double precoF = double.Parse(Console.ReadLine()!);
            frutas.Preco = precoF;

            Console.WriteLine("qual a quantidade da fruta ?");
            int qtdF = int.Parse(Console.ReadLine()!);
            frutas.Quantidade = qtdF;
            frutas.Resultado();
            break;


        case "5":
            Console.WriteLine("saindo do sistema ");
            repeticao = false;
            break;

        default:
            Console.Write("Opção inválida , tente novamente ");
            break;
    }
}