using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortalDeProdutosClientes.Dominain.DTOs
{
    public record GraficoDadosDto(
       List<string> Labels,
       List<decimal> Valores
    );
}
