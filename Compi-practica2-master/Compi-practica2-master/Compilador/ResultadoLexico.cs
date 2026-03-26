using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compilador
{
    public class ResultadoLexico
    {
        public List<Token> Tokens { get; } = new List<Token>();
        public List<string> Avisos { get; } = new List<string>();

        public void AgregarAviso(string mensaje)
        {
            Avisos.Add(mensaje);
        }

        public string FormatoAgrupado()
        {
            var sb = new StringBuilder();
            var grupos = Tokens.GroupBy(t => t.Linea);

            foreach (var grupo in grupos)
            {
                sb.Append($"[{grupo.Key}] ");
                foreach (var token in grupo)
                {
                    sb.Append($"[{token.Tipo}] ");
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}
