using System;

namespace Atividade13
{
	public class Carteira
	{
		private int idade;
		private string carteiraSituacao;
		
		public int Idade
		{
			get{return idade;}
			set{idade = value;}
		}
		public string CarteiraSituacao
		{
			get{return carteiraSituacao;}
			set{carteiraSituacao = value;}
		}
		
		public string Resultado()
		{
			if( idade >= 18 && carteiraSituacao == "sim" || carteiraSituacao == "Sim")
			{
				return "Maior de idade e possui carteira de motorista. Você pode dirigir!";
			}
			else if(carteiraSituacao == "nao" || carteiraSituacao == "Nao")
			{
				return "Não possui carteira de motorista. Não pode dirigir!";
			}
			else
			{
				return "Menor de idade não possui carteira. Não pode dirigir!";
			}
			
		}
		
	}
}
