using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Atividade11
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		void BtnCalcularEquacaoClick(object sender, EventArgs e)
		{
			Calculo calculo = new Calculo();
				
			calculo.ValorA = Convert.ToInt16(txtValorA.Text);
			calculo.ValorB = Convert.ToInt16(txtValorB.Text);
			calculo.ValorC = Convert.ToInt16(txtValorC.Text);
			
			string calculadora = calculo.Calculadora();
			lblMostrarResultado.Text = calculadora;
		}	
	}
}
