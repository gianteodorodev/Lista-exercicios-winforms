using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Atividade_22
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		void BtnverificarClick(object sender, EventArgs e)
		{
			Verificacao verificacao = new Verificacao();
			verificacao.Numero = int.Parse (txtnumero.Text);
			
			string resultado = verificacao.Verificar();
			lblverificacao.Text = resultado;
		}
	}
}
