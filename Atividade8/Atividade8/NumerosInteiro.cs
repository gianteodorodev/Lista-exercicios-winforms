using System;

namespace Atividade8
{
	public class NumerosInteiro
	{
		private int num1;
		private int num2;
		private int num3;
		
		public int Num1
		{
			get{return num1;}
			set{num1 = value;}
		}
		
		public int Num2
		{
			get{return num2;}
			set{num2 = value;}
		}
			
		public int Num3
		{
			get{return num3;}
			set{num3 = value;}
		}
		public string EncontrarMaior()
		{
			if (num1 == num2 && num1 == num3)
			{
				return " Os três números são números iguais";
			}
			else if (num1 > num2 && num1 > num3)
			{
				return num1 + " é o número maior";
			}
			else if (num2 > num1 && num2 > num3)
			{
				return num2 + " é o número maior";
			}
			else if (num3 > num1 && num3 > num2)
			{
				return num3 + " é o número maior";
			}
			else
			{
				return "Existe dois números iguais.";
			}
		}		
	}
}
