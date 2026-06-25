using System;

namespace Atividade15
{
	public class Verificar
	{
		private string diploma;
		private int idade;
		
		public string Diploma
		{
			get{return diploma;}
			set{diploma = value;}
		}
		public int Idade
		{
			get{return idade;}
			set{idade = value;}
		}
		
		public string VerificarQualificação()
		{
			if( idade >= 21 && diploma == "sim" || diploma == "Sim")
			{
				return "Parabéns, você está qualificado para a vaga!";
			}
			else if(diploma == "nao" || diploma == "Nao")
			{
				return "Infelizmente, você não está qualificado para a vaga!";
			}
			else
			{
				return "Infelizmente, você não está qualificado para a vaga!";
			}
		}
	}
}
