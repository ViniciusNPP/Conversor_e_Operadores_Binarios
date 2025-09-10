using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conversor_Binario_para_Decimal
{
    internal class And : Binarios, IBinarioOperacao
    {
        private bool validez = false;
        private string binario1 = "";
        private string binario2 = "";

        public bool Validez 
        { 
            get { return validez; } 
            private set { validez = value; } 
        }

        public string Binario1
        {
            get { return binario1; }
            set
            {
                binario1 = Binario(value);
                if (binario1 != "") validez = true;
                else validez = false;
            }
        }

        public string Binario2
        {
            get { return binario2; }
            set
            {
                binario2 = Binario(value);
                if (binario2 != "") validez = true;
                else validez = false;
            }
        }

        public void OperacaoAnd(string bin1, string bin2)
        {
            string resultado = "";

            if (validez)
            {
                int[] lenghts = { bin1.Length, bin2.Length };
                int maxLength = lenghts.Max();

                if (lenghts[0] < maxLength) bin1 = bin1.PadLeft(maxLength, '0');
                else if (lenghts[1] < maxLength) bin2 = bin2.PadLeft(maxLength, '0');

                for (int i = 0; i < maxLength; i++)
                {
                    if (bin1[i] == '1' && bin2[i] == '1') resultado += '1';
                    else resultado += '0';
                }
            }
            Console.WriteLine($"\n{Binario1} AND {Binario2} = {resultado}\n");
            validez = false;
        }
    }
}
