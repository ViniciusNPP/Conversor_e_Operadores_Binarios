using Conversor_Binario_para_Decimal;
using System;

class Painel
{
    public static void PreencherBinarios(IBinarioOperacao op)
    {
        for (int i = 0; i < 2; i++)
        {
            Console.Write($"{i + 1}° Número binário: ");
            string? binario = Console.ReadLine();

            if (binario == "2")
            {
                Console.Clear();
                break;
            }

            if (i == 0) op.Binario1 = binario ?? "";
            else op.Binario2 = binario ?? "";

            if (!op.Validez)
            {
                Console.Clear();
                Console.Write("ERRO");
                Thread.Sleep(2000);
                Console.Clear();
                break;
            }
        }
    }
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("================================");
            Console.WriteLine(" CONVERSOR DE BINÁRIO E DECIMAL");
            Console.WriteLine("================================");

            Console.WriteLine("1- Converter Binário para Decimal");
            Console.WriteLine("2- Converter Decimal para Binário");
            Console.WriteLine("3- Operação Binária 'AND'");
            Console.WriteLine("4- Operação Binária 'OR'");
            Console.WriteLine("5- Operação Binária 'XOR'");
            Console.WriteLine("6- Sair");
            Console.Write("==> ");
            string? escolha = Console.ReadLine();
            Console.WriteLine("================================");

            switch (escolha)
            {
                case "1":
                    Conversor c = new Conversor();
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
                    c = new Conversor();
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
                    And ca = new And();
                    while (!ca.Validez)
                    {
                        Console.Clear();
                        Console.WriteLine("================================");
                        Console.WriteLine("     OPERAÇÃO BINÁRIA 'AND'");
                        Console.WriteLine("================================");
                        Console.WriteLine("Digite 2 para sair\n");

                        PreencherBinarios(ca);
                    }
                    ca.OperacaoAnd(ca.Binario1, ca.Binario2);
                    Console.WriteLine("================================");
                    break;

                case "4":
                    Or co = new Or();
                    while (!co.Validez)
                    {
                        Console.Clear();
                        Console.WriteLine("================================");
                        Console.WriteLine("     OPERAÇÃO BINÁRIA 'OR'");
                        Console.WriteLine("================================");
                        Console.WriteLine("Digite 2 para sair\n");

                        PreencherBinarios(co);
                    }

                    co.OperacaoOr(co.Binario1, co.Binario2);
                    Console.WriteLine("==========o======================");
                    break;

                case "5":
                    Xor cx = new Xor();
                    while (!cx.Validez)
                    {
                        Console.Clear();
                        Console.WriteLine("================================");
                        Console.WriteLine("     OPERAÇÃO BINÁRIA 'XOR'");
                        Console.WriteLine("================================");
                        Console.WriteLine("Digite 2 para sair\n");

                        PreencherBinarios(cx);
                    }

                    cx.OperacaoXor(cx.Binario1, cx.Binario2);
                    Console.WriteLine("================================");
                    break;

                case "6":
                    Environment.Exit(0);
                    break;

                default:
                    Console.WriteLine("OPÇÃO INVÁLIDA.");
                    break;
            }
        }
    }
}
