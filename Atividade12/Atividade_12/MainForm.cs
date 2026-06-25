using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Atividade_12
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		void BtnverificarClick(object sender, EventArgs e)
		{
	
			TipoNumero tiponumero = new TipoNumero();
			tiponumero.Numero= int.Parse(txtnumero.Text);
			string resultado = tiponumero.ImparOuPar();
			lblverificado.Text= "Seu número é: " + resultado; 
		}
	}
}
