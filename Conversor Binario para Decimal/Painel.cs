using Conversor_Binario_para_Decimal;
using System;

class Painel
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("================================");
            Console.WriteLine(" CONVERSOR DE BINÁRIO E DECIMAL");
            Console.WriteLine("================================");

            Console.WriteLine("1- Converter Binário para Decimal");
            Console.WriteLine("2- Converter Decimal para Binário");
            Console.WriteLine("3- Sair");
            Console.Write("==> ");
            string? escolha = Console.ReadLine();
            Console.WriteLine("================================");

            Conversor c = new Conversor();
            And cA = new And();

            switch (escolha)
            {
                case "1":
                    string? numero = "";
                    while (!c.Validez)
                    {
                        Console.Clear();
                        Console.WriteLine("================================");
                        Console.WriteLine("      BINÁRIO PARA DECIMAL");
                        Console.WriteLine("================================");
                        Console.WriteLine("Digite 2 para sair\n");

                        Console.Write("Número Binário: ");
                        numero = Console.ReadLine();

                        if (numero == "2") 
                        {
                            Console.Clear();
                            break; 
                        }
                        
                        c.NumeroBinario = numero ?? "";
                    }
                    if (numero == "2") { break; }

                    c.ConverterBinarioDecimal(c.NumeroBinario);
                    Console.WriteLine("================================");
                    break;

                case "2":
                    numero = "";
                    while (!c.Validez)
                    {
                        Console.Clear();
                        Console.WriteLine("================================");
                        Console.WriteLine("      DECIMAL PARA BINÁRIO");
                        Console.WriteLine("================================");
                        Console.WriteLine("Digite 2 para sair\n");

                        Console.Write("Número Decimal: ");
                        numero = Console.ReadLine();

                        if (numero == "2")
                        {
                            Console.Clear();
                            break;
                        }

                        c.NumeroDecimal = numero ?? "";
                    }
                    if (numero == "2") { break; }

                    c.ConverterDecimalBinario(c.NumeroDecimal);
                    Console.WriteLine("================================");
                    break;

                case "3":
                    Environment.Exit(0);
                    break;

                case "4":
                    cA.Binario1 = "010110";
                    cA.Binario2 = "1010";
                    cA.OperacaoAnd(cA.Binario1, cA.Binario2);
                    break;

                default:
                    Console.WriteLine("OPÇÃO INVÁLIDA.");
                    break;
            }
        }
    }
}
