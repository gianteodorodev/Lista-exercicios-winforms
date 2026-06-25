using System;

namespace Atividade_22
{
	public class Verificacao
	{
		private int numero;
		
		public int Numero 
		{
			get{return numero;}
			set{numero = value;}
		}
		
		public string Verificar()
		{
			if(numero > 10 || numero <0)
			{
				return "Número inválido! Tente novamente...";
			}
			else
			{
				return "Número válido!";
			}
		}
	}
}
