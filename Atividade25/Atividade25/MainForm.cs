using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Atividade25
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		void BtnVerificarCancelamentoClick(object sender, EventArgs e)
		{
			Cancelamento cancelamento = new Cancelamento();
			
			cancelamento.Confirmar = txtCancelar.Text;
			
			string verificarCancelamento = cancelamento.VerificarCancelamento();
			lblMostrarResultado.Text = verificarCancelamento;
		}
	}
}
