using System;

namespace Atividade_24
{
	public class VerificarPalavra
	{
		private string palavra;
		
		public string Palavra
		{
			get{return palavra;}
			set{palavra = value;}
		}
		
		public string Verificar()
		{
			if(palavra != "")
			{
				return "Palavra válida! Congrats";
			}
			else
			{
				return "Palavra está vazia. Digite uma palavra novamente.";
			}
		}
	}
}
