using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Atividade9
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		void BtnOrdenarDecrescenteClick(object sender, EventArgs e)
		{
			OrdemDecrescente ordem = new OrdemDecrescente();
			
			ordem.Numero1 = Convert.ToDouble(txtNumero1.Text);
			ordem.Numero2 = Convert.ToDouble(txtNumero2.Text);
			ordem.Numero3 = Convert.ToDouble(txtNumero3.Text);
			
			string mostrarOrdem = ordem.MostrarOrdem();
			lblMostrarResultado.Text = mostrarOrdem;
		}
	}
}
