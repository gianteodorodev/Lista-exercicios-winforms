using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Atividade8
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		void BtnEncontrarMaiorClick(object sender, EventArgs e)
		{
			NumerosInteiro numInteiro = new NumerosInteiro();
			
			numInteiro.Num1 = Convert.ToInt16(txtNumero1.Text);
			numInteiro.Num2 = Convert.ToInt16(txtNumero2.Text);
			numInteiro.Num3 = Convert.ToInt16(txtNumero3.Text);
			
			string encontrarMaior = numInteiro.EncontrarMaior();
			lblMostrarResultado.Text = encontrarMaior;
		}
	}
}
