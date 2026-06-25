using System;

namespace Atividade_20
{
	public class Compra
	{
		private string comprar;
		
		public string Comprar
		{
			get{return comprar;}
			set{comprar = value;}
		}
		
		public string VerificarCompra()
		{
			if(comprar == "sim" || comprar == "s")
			{
				return "Obrigado pela compra!"; 
			}
			else
			{
				return "Compra não executada";
			}
		}
	}
}
