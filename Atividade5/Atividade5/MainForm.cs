using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Atividade5
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		void BtnClassificarNumeroClick(object sender, EventArgs e)
		{
			int numero = Convert.ToInt32(txtNumero.Text);
			
			if (numero < 0)
			{
				lblMostrarResultado.Text = "Negativo";
			}
			else if (numero > 0)
			{
				lblMostrarResultado.Text = "Positivo";
			}
			else
			{
				lblMostrarResultado.Text = "Nulo";
			}	
		}
	}
}
