using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Atividade16
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		void BtnValidarAcessoClick(object sender, EventArgs e)
		{
			Pessoa pessoa = new Pessoa();
			
			pessoa.Nome = txtNome.Text;
			pessoa.Idade = int.Parse(txtIdade.Text);
			
			string validarAcesso = pessoa.ValidarAcesso();
			lblMostrarResultado.Text = validarAcesso;
		}
	}
}
