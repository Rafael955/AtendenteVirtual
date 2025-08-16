using AtendenteVirtual.Entities;
using AtendenteVirtual.Interfaces;
using AtendenteVirtual.Repositories;
using AtendenteVirtual.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtendenteVirtual.Controllers
{
    /// <summary>
    /// Controlador para entrada de dados de antendimento.
    /// </summary>
    public class AtendimentoController
    {
        /// <summary>
        /// Método para executar um atendimento
        /// </summary>
        public void RealizarAtendimento()
        {
            Console.WriteLine("\nNOVO ATENDIMENTO (SUPORTE DE TI):");

            var atendimento = new Atendimento();

            Console.Write("INFORME O SEU NOME .......: ");
            atendimento.NomeUsuario = Console.ReadLine() ?? string.Empty;

            Console.Write("ESCREVA A SUA PERGUNTA ...: ");
            atendimento.Pergunta = Console.ReadLine() ?? string.Empty;

            AtendimentoService atendimentoService = new AtendimentoService();

            atendimento.Resposta = atendimentoService.EnviarPergunta(atendimento.NomeUsuario, atendimento.Pergunta);

            Console.WriteLine("\nRESPOSTA: " + atendimento.Resposta);

            Console.Write("\nCOMO DESEJA EXPORTAR ESTES DADOS? (1)XML OU (2)JSON ....: ");
            var opcao = Console.ReadLine();

            //Objeto da interface com valor inicial null
            IAtendimentoRepository? atendimentoRepository = null;

            //Estrutura de decisão
            switch (opcao)
            {
                case "1":
                    //EXEMPLO DE POLIMORFISMO!
                    atendimentoRepository = new AtendimentoRepositoryXML();
                    break;
                case "2":
                    //EXEMPLO DE POLIMORFISMO!
                    atendimentoRepository = new AtendimentoRepositoryJSON();
                    break;
                default:
                    Console.WriteLine("\nOPCAO INVÁLIDA!");
                    return; //finalizar método
            }

            //Exportar os dados
            atendimentoRepository?.SalvarAtendimento(atendimento);

            Console.WriteLine("\nDADOS GRAVADOS COM SUCESSO!");
        }
    }
}
