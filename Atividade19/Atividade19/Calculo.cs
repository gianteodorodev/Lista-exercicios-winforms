using System;

namespace Atividade19
{
	public class Calculo
	{
		private int numero;
		
		
		public int Numero
		{
			get{return numero;}
			set{numero = value;}
		}
		
		public string VerificarDivisibilidade ()
		{
			if (numero % 3 == 0 || numero % 5 == 0)
			{
				return "O número é divisível por 3 ou por 5!";
			}
			else
			{
				return "O número não é divisível por 3 ou por 5!";
			}
		}
	}
}
