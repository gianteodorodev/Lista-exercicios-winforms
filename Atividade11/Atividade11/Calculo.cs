using System;

namespace Atividade11
{
	public class Calculo
	{
		private int valorA;
		private int valorB;
		private int valorC;
		
		public int ValorA
		{
			get{return valorA;}
			set{valorA = value;}
		}
		public int ValorB
		{
			get{return valorB;}
			set{valorB = value;}
		}
		public int ValorC
		{
			get{return valorC;}
			set{valorC = value;}
		}
		
		public string Calculadora()
		{
			if(valorA == 0)
			{
				return "Não é uma equação do segundo grau!";
			}
			double delta = ( valorB * valorB) - (4 * valorA * valorC);
			
			if(delta < 0)
			{
				return "A equação não possui raízes reais.";
			}
			else if (delta == 0)
			{
				double x = - valorB / (2 * valorA);
				return "Delta = 0. raiz única: X = " + x ;
			}
			else
			{
				double x1 = (-valorB + Math.Sqrt(delta)) / (2 * valorA);
				double x2 = (-valorB - Math.Sqrt(delta)) / (2 * valorA);
				return "Raízes reais calculadas: 1º raiz = " + x1 + " / " + " 2º raiz " + x2;
			}
		}	
	}
}
