using System;

namespace Atividade_18
{
	public class Cafeteria
	{
		private string acucar; 
		private string leite;
		
		public string Acucar 
		{
			get{return acucar;}
			set{acucar = value;}
		}
		public string Leite 
		{
			get{return leite;}
			set{leite = value;}
		}
		
		public string PrepararCafe()
		{
			if(acucar == "sim" && leite == "sim")
			{
				return "Café com adicional preparado!";
			}
			else if(acucar == "não" && leite == "não")
			{
				return "Café sem adicional preparado";
			}
			else
			{
				return "Seu café tem um adicional ";
			}
			
		}
	}
}
