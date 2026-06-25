using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Atividade19
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		void BtnVerificarDivisibilidadeClick(object sender, EventArgs e)
		{
			Calculo calculo = new Calculo();
			
			calculo.Numero = int.Parse(txtNumero.Text);
			
			string verificar = calculo.VerificarDivisibilidade();
			lblMostrarResultado.Text = verificar;
		}	
	}
}
