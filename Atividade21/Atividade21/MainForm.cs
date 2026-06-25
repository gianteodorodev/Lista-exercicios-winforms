using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Atividade21
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		void BtnVerificarUsuarioClick(object sender, EventArgs e)
		{
			Usuario usuario = new Usuario();
			
			usuario.Nome = txtNome.Text;
			
			string verificarUsuario = usuario.VerificarUsuario();
			lblMostrarResultado.Text = verificarUsuario;
			                                                  
		}
	}
}
