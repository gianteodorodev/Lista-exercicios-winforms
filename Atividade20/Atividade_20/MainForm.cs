using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Atividade_20
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();			

		}
		void BtnconfirmarClick(object sender, EventArgs e)
		{
			Compra compra = new Compra();
			compra.Comprar = txtcompra.Text;
			
			lblsaida.Text= compra.VerificarCompra();
			
		}
	}
}
