using System;
namespace Atividade_12
{
	public class TipoNumero
	{
		//ATRIBUTOS = CARACTERÍSTICAS DO OBJETO ALUNO
		private int numero; 
		private string tiponumero;
		
		// Métodos Get e Set
		
		public int Numero
		{
			get{return numero;}
			set{numero = value;}
		}
		
		public string Tiponumero
		{
			get{return tiponumero;}
			set{tiponumero = value;}
		}
		
		//Métodos= ações do objeto 
		
		public string ImparOuPar()
		{
			
			if(Numero % 2 == 0)
			{
				return "Seu número é par";
			}
			else
			{
				return "Seu número é ímpar";
			}
		}
	}
}
