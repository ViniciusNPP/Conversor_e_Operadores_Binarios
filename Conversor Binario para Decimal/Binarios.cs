using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conversor_Binario_para_Decimal
{
    internal class Binarios
    {
        public string Binario(string num)
        {
            bool resultado = num.All(c => c == '0' || c == '1');

            if (num.All(char.IsDigit) && resultado && num.Length <= 8)
            {
                return num;
            }
            else
            {
                Console.WriteLine("Número inválido.");
                Console.WriteLine("Para ser número binário, só pode conter 0 e 1 e ter no máximo 8 dígitos.");

                Thread.Sleep(3000);
                Console.Clear();
                return "";
            }
        }
    }
}
