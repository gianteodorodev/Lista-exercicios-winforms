using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Atividade4
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		void BtnVerificarMetadeClick(object sender, EventArgs e)
		{
			double numero = Convert.ToDouble(txtNumero.Text);
			
			if(numero > 10)
			{
				double resultado = numero / 2;
				lblMostrarResultado.Text = resultado.ToString();
			}
			else
			{
				lblMostrarResultado.Text= "Condição não atendida";
			}
			
		}
		
		
		
		
		
		
		
		
		
		
		
		
	}
}
