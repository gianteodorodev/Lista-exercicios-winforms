using System;

namespace Atividade16
{
	public class Pessoa
	{
		private string nome;
		private int idade;
		
		public string Nome
		{
			get{return nome;}
			set{ nome = value;}
		}
		public int Idade
		{
			get{return idade;}
			set{idade = value;}
		}
		
		public string ValidarAcesso()
		{
			if(nome.Length > 3 && idade >= 18)
			{
				return "Acesso permitido.";
			}
			else
			{
				return "Acesso negado.";
			}
		}
	}
}
