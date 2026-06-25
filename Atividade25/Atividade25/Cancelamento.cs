using System;

namespace Atividade25
{
	public class Cancelamento
	{
		private string confirmar;
		
		public string Confirmar
		{
			get{return confirmar;}
			set{confirmar = value;}
		}
		
		public string VerificarCancelamento()
		{
			if (confirmar == "sim")
			{
				return "Ok, cancelamento da operação cancelado.";
			}
			else if (confirmar == "nao")
			{
				return "Por favor, confirme o cancelamento da operação.";
			}
			else
			{
				return "Por favor, apenas digite (sim) ou (nao).";
			}
		}
	}
}
