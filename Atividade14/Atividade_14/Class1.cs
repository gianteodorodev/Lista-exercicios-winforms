using System;

namespace Atividade_14
{
	public class CompraDeCarro
	{
		private string desejo;
		private string dinheiro; 
		
		public string Desejo
		{
			get{return desejo;}
			set{desejo = value;}
		}
		
		public string Dinheiro
		{
			get{return dinheiro;}
			set{dinheiro = value;}
		}
		
		public string VerificarCompra()
		{
			if(desejo == "sim" && dinheiro == "sim")
			{
				return "Parabéns, você pode comprar um carro novo!";
			}
			else
			{
				return "Sentimos muito, mas você não atende um dos requisitos. Tente novamente"; 
			}
		}
	}
}
