using System;

namespace Atividade9
{
	public class OrdemDecrescente
	{
		private double numero1;
		private double numero2;
		private double numero3;
		
		public double Numero1
		{
			get{return numero1;}
			set{numero1 = value;}   
		}
		public double Numero2
		{
			get{return numero2;}
			set{numero2 = value;}
		}
		public double Numero3
		{
			get{return numero3;}
			set{numero3 = value;}
		}
		
		public string MostrarOrdem()
		{
			if(numero1 >= numero2 && numero1 >= numero3)
			{
				if(numero2 >= numero3) return numero1 + " , " + numero2 + " e " + numero3;
				else return numero1 + " , " + numero3 + " e " + numero2;
			}
			else if (numero2 >= numero1 && numero2 >= numero3)
			{
				if(numero1 >= numero3) return numero2 + " , " + numero1 + " e " + numero3;
				else return numero2 + " , " + numero3 + " e " + numero1;
			}
			else
			{
				if(numero1 >= numero2) return numero3 + " , " + numero1 + " e " + numero2;
				else return numero3 + " , " + numero2 + " e " + numero1;
			}
		}
	}
}
