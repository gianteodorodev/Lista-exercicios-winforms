using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Atividade13
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		void BtnVerificarDirecaoClick(object sender, EventArgs e)
		{
			Carteira carteira = new Carteira();
			
			carteira.Idade = int.Parse(txtIdade.Text);
			carteira.CarteiraSituacao = txtCarteira.Text;
			
			string resultado = carteira.Resultado();
			lblMostrarResultado.Text = resultado;
		}
		
		
	}
}
