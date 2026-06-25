using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Atividade_24
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		void BtnverificarClick(object sender, EventArgs e)
		{
			VerificarPalavra palavra = new VerificarPalavra();
			palavra.Palavra = txtpalavra.Text;
			
			string resultado = palavra.Verificar(); 
			lblresultado.Text = resultado;	
		}
	}
}
