using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Atividade15
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		void BtnVerificarVagaClick(object sender, EventArgs e)
		{
			Verificar verificar = new Verificar();
			
			verificar.Diploma = txtDiploma.Text;
			verificar.Idade = int.Parse(txtIdade.Text);
			
			string verificarQualificação = verificar.VerificarQualificação();
			lblMostrarResultado.Text = verificarQualificação;
		}
	}
}
