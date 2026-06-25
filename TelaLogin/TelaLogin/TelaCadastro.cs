using System;
using System.Drawing;
using System.Windows.Forms;

namespace TelaLogin
{
	public partial class TelaCadastro : Form
	{
		public TelaCadastro()
		{
			InitializeComponent();
		}
		void BtnCriarClick(object sender, EventArgs e)
		{
			string NovoUsuario;
	     	string NovaSenha;
	     	
	     	NovoUsuario = txtNovoUsuario.Text;
	     	NovaSenha = txtNovaSenha.Text;
	     	
	        MainForm Login = new MainForm();
	     	Login.Show();
	     	this.Hide();
		}
		void TelaCadastroFormClosed(object sender, FormClosedEventArgs e)
		{
			MainForm Login = new MainForm();
	     	Login.Show();
	     	this.Hide();
		}
		
		
	
	
	
	
	
	
	}
}
