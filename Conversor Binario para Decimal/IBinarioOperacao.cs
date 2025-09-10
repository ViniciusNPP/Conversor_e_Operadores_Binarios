using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conversor_Binario_para_Decimal
{
    internal interface IBinarioOperacao
    {
        public string Binario1 { get; set; }
        public string Binario2 { get; set; }
        public bool Validez { get; }
    }
}
