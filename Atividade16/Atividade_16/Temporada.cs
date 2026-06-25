using System;

namespace Atividade_16
{
	public class Temporada
	{
		private string assinante; 
		private string assistiu; 
		
		public string Assinante
		{
			get{return assinante;}
			set{assinante = value;}
		}
		
		public string Assistiu 
		{
			get{return assistiu;}
			set{assistiu = value;}
		}
		
		public string VerificarNovaTemp()
		{
			if(assistiu == "sim" && assinante == "sim")
			{
				return "Ótimo, agora você pode assistir à nova temporada!";
			}
			else
			{
				return "Sinto muito, mas você não atende a um dos requisitos"; 
			}
		}
	}
}
