using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace VerificarParImpar
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		
	
		void BtnVerificarClick(object sender, EventArgs e)
		{
			string numero;
			numero = txtNumero.Text;
			int num = int.Parse(numero);
			if (num % 2 == 0)
			{
				MessageBox.Show("Esse é número é par", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			else
			{
				MessageBox.Show("Esse é número é ímpar", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			
		}
		void BtnVerificarEnter(object sender, EventArgs e)
		{
			string numero;
			numero = txtNumero.Text;
			int num = int.Parse(numero);
			if (num % 2 == 0)
			{
				MessageBox.Show("Esse é número é par", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			else
			{
				MessageBox.Show("Esse é número é ímpar", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
		}
	}
}
