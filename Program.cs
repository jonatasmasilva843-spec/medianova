//Código com utilização de métodos  
double numero1 = LerNumero("Digite o primeiro número:");
double numero2 = LerNumero("Digite o segundo número:");

ExibirMenu();

int opcao = int.Parse(Console.ReadLine());

double resultado = Calcular(opcao, numero1, numero2);

Console.WriteLine($"Resultado: {resultado}");

//Métodos
static double LerNumero(string mensagem)
{
    Console.WriteLine(mensagem);
    return double.Parse(Console.ReadLine());
}

static void ExibirMenu()
{
    Console.WriteLine("Escolha a operação");
    Console.WriteLine("1 - Soma");
    Console.WriteLine("2 - Subtração");
    Console.WriteLine("3 - Multiplicação");
    Console.WriteLine("4 - Divisão");
    Console.WriteLine("5 - Media");
    Console.WriteLine("6 - Dobro");
    Console.WriteLine("7 - Resto da Divisão");
}

static double Calcular(int opcao, double numero1, double numero2)
{
    switch (opcao)
    {
        case 1:
            return Somar(numero1, numero2);
        case 2:
            return Subtrair(numero1, numero2);
        case 3:
            return Multiplicar(numero1, numero2);
        case 4:
            return Dividir(numero1, numero2);
        case 5:
            return Media(numero1, numero2);
        case 6:
              Dobro(numero1, numero2);
               return 0;
        case 7:
            return Restodadivisão(numero1, numero2);

        default:
            Console.WriteLine("Opção inválida.");
            return 0;
    }
}

static double Somar(double numero1, double numero2)
{
    return numero1 + numero2;
}

static double Subtrair(double numero1, double numero2)
{
    return numero1 - numero2;
}

static double Multiplicar(double numero1, double numero2)
{
    return numero1 * numero2;
}

static double Dividir(double numero1, double numero2)
    {
        return numero1 / numero2;
    }
    
static double Media(double numero1, double numero2)
    {
        return (numero1 + numero2) / 2;
    }
static void Dobro (double numero1, double numero2)
    {
      Console.WriteLine($"dobro do primeiro numero:{numero1 * 2}");
      Console.WriteLine($"dobro do primeiro numero:{numero2 * 2}");
    }
static double Restodadivisão (double numero1, double numero2)
{ 
    if (numero2 == 0)
    {
        Console.WriteLine ("Não é possivel calcular o resto da divisão por 0");
        return 0;
    }
      return numero1 % numero2;

}