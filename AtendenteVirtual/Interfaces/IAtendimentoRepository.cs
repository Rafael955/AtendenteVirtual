using AtendenteVirtual.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtendenteVirtual.Interfaces
{
    /// <summary>
    /// Interface para abstração do repósitorio de atendimentos
    /// </summary>
    public interface IAtendimentoRepository
    {
        //Método abstrato
        void SalvarAtendimento(Atendimento atendimento);
    }
}
