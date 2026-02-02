using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace trilha_net_desenvolvimento_copilot.Models
{
    public class InformacoesCartao
    {
        public int NumeroCartao { get; set; }

        public DateTime Validade { get; set; }

        public int CVV { get; set; }

    }
}