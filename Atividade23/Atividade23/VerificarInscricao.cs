using System;

namespace Atividade23
{
	public class VerificarInscricao
	{
		private string inscricao;
		
		public string Inscricao
		{
			get{return inscricao;}
			set{inscricao = value;}
		}
		public string Verificar()
		{
			if (inscricao == "sim")
			{
				return "obrigado por confiar em nosso trabalho!";
			}
			else if (inscricao == "nao")
			{
				return "Por favor,  atualize sua inscrição para continuar usufruindo dos benefícios do clube.";
			}
			else
			{
				return "Por favor, apenas digite (sim) ou (nao) neste mesmo seguimento.";
			}
		}
	}
}
