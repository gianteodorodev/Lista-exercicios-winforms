using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Atividade_14
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		void BtnVerificarCompraClick(object sender, EventArgs e)
		{
			CompraDeCarro compradecarro = new CompraDeCarro();
			compradecarro.Desejo= txtDesejoCarro.Text; 
			compradecarro.Dinheiro= txtDinheiro.Text;
			
			string resultado = compradecarro.VerificarCompra();
			lblresultadofinal.Text = "" + resultado;
		}
	}
}
