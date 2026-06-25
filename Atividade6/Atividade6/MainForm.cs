using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Atividade6
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		void BtnVerificarDivisibilidadeClick(object sender, EventArgs e)
		{
			double numero = Convert.ToDouble(txtNumero.Text);
			
			if(numero % 3 == 0 && numero % 7 == 0)
			{
				lblMostrarResultado.Text = "Esse número é divisível por 3 e 7";
			}
			else 
			{
				lblMostrarResultado.Text = "Esse número é não divisível por 3 e 7";
			}
		}	
	}
}
