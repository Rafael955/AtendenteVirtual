using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtendenteVirtual.Entities
{
    public class Atendimento
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string NomeUsuario { get; set; } = string.Empty;

        public DateTime DataAtendimento { get; set; } = DateTime.Now;

        public string Pergunta { get; set; } = string.Empty;

        public string Resposta { get; set; } = string.Empty;
    }
}
