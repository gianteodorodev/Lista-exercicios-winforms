using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Atividade7
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		void BtnVerificarDivisoresClick(object sender, EventArgs e)
		{
			double numero = Convert.ToDouble(txtnumero.Text);
			
			if (numero % 10 == 0)
			{
				lblMostrarResultado.Text = numero + " é divisível por 10, 5 e 2!";
			}
			else if (numero % 5 == 0)
			{
				lblMostrarResultado.Text = numero + " é divisível somente por 5!";
			}
			else if (numero % 2 == 0)
			{
				lblMostrarResultado.Text = numero + " é divisível somente por 2!";
			}
			else 
			{
				lblMostrarResultado.Text = numero + " Não é divisível por nenhum deles!";
			}
		}	
	}
}
