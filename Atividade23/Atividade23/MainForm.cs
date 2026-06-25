using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Atividade23
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		void BtnVerificarClubeClick(object sender, EventArgs e)
		{
			VerificarInscricao verificarInscricao = new VerificarInscricao();
			
			verificarInscricao.Inscricao = txtMembroAtivo.Text;
			
			string verificar = verificarInscricao.Verificar();
			lblMostrarResultado.Text = verificar;
		}	
	}
}
