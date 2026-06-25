using System;
namespace Atividade_10
{
	public class Aluno
	{
		//ATRIBUTOS = CARACTERÍSTICAS DO OBJETO ALUNO
		private string classificacao;
		private int idade; 
		
		// Métodos Get e Set 
		
		public string Classificacao
		{   get{return classificacao;}
			set{classificacao = value;}
		}
		
		public int Idade
		{
			get{return idade;}
			set{idade = value;}
		}
		
		//MÉTODOS = AÇÕES DO OBJETO
		
		public string VerificarClassificacao()
		{
			if(idade > 5 && idade <= 7)
			{
				return "Infantil A";
			}
			else if(idade >= 8 && idade <= 10)
			{
				return "Infantil B";
			}
			else if(idade >=11 && idade <= 13)
			{
				return "Juvenil A"; 
			}
			else if(idade >= 14 && idade <= 17)
			{
				return "Juvenil B";
			}
			else{
				return "Sênior";
			}
		}
	}
}
