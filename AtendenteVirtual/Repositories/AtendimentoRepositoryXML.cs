using AtendenteVirtual.Entities;
using AtendenteVirtual.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace AtendenteVirtual.Repositories
{
    /// <summary>
    /// Implementação do repositorio de atendimentos para exportar XML
    /// </summary>
    public class AtendimentoRepositoryXML : IAtendimentoRepository
    {
        public void SalvarAtendimento(Atendimento atendimento)
        {
            //Serializar os dados do objeto Atendimento para XML
            var serializer = new XmlSerializer(typeof(Atendimento));

            //Criando um arquivo XML na máquina local
            using (var streamWriter = new StreamWriter($"c:\\temp\\atendimento_{atendimento.Id}.xml"))
            {
                //Exportar os dados do atendimento para XML
                serializer.Serialize(streamWriter, atendimento);
            }
        }
    }
}
