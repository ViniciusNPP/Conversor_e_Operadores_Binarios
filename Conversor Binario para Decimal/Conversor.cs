using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conversor_Binario_para_Decimal
{
    internal class Conversor : Binarios
    {
        private string numeroDecimal = "";
        private string numeroBinario = "";
        private bool validez = false;

        public string NumeroDecimal
        {
            get { return numeroDecimal; }
            set
            {
                if (value.All(char.IsDigit) && int.Parse(value) <= 255)
                {
                    numeroDecimal = value;
                    validez = true;
                }
                else 
                {
                    Console.Clear();
                    Console.WriteLine("Número inválido.\nTem que ser menor ou igual a 255");
                    validez = false;

                    Thread.Sleep(3000);
                    Console.Clear();
                }
            }
        }

        public string NumeroBinario
        {
            get { return numeroBinario; }
            set
            {
                numeroBinario = Binario(value);

                if (numeroBinario != "") validez = true;
                else validez = false;
            }
        }

        public bool Validez
        {
            get { return validez; }
            private set { validez = value; }
        }

        public void ConverterBinarioDecimal(string numeroBinario)
        {
            if (validez)
            {
                int length = numeroBinario.Length - 1;
                int numeroDecimal = 0;

                for (int i = length; i >= 0; i--)
                {
                    if (numeroBinario[length - i] == '1')
                    {
                        numeroDecimal += (int)Math.Pow(2, i);
                    }
                }
                Console.WriteLine($"Número Decimal = {numeroDecimal}");
                validez = false;
            }

        }

        public void ConverterDecimalBinario(string numeroDecimal)
        {
            if (validez)
            {
                string numeroBinario = "";
                int numero = int.Parse(numeroDecimal);
                int numeroAux = 0;

                for (int i = 7; i >=0; i--)
                {
                    int potencia = (int)Math.Pow(2, i);
                    numeroAux += potencia;

                    if (numero < numeroAux)
                    {
                        numeroBinario += "0";
                        numeroAux -= potencia;
                    }
                    else if (numero > numeroAux)
                    {
                        numeroBinario += "1";
                    } else
                    {
                        numeroBinario += "1";
                        if (numeroBinario.Length < 8)
                        {
                            while (numeroBinario.Length < 8)
                            {
                                numeroBinario += "0";
                            }
                        }
                        break;
                    }
                }
                Console.WriteLine($"Número Binário = {numeroBinario}");
                validez = false;
            }
        }
    }
}
