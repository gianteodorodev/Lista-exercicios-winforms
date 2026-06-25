using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace TelaLogin
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		void BtnEntrarClick(object sender, EventArgs e)
		{
			string usuario;
			string senha;
			
			usuario = txtUsuario.Text;
			senha = txtSenha.Text;
			
			if (usuario != "" && senha != "")
			{
				MessageBox.Show("Bem Vindo ao sistema", "Login realizado com sucesso", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
				txtUsuario.Clear();
				txtSenha.Clear();
				
				TelaInicial telaInicialSistema = new TelaInicial();
				telaInicialSistema.lblNomeUsuario.Text = usuario;
				
				
				telaInicialSistema.Show();
				this.Hide();
			}
			else
			{
				MessageBox.Show("Usuário ou senha inválidos!", "Login não realizado", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
				txtUsuario.Clear();
				txtSenha.Clear();
			}	
		}
		void PictureBoxSenhaClick(object sender, EventArgs e)
		{
			if (txtSenha.PasswordChar == '#')
			{
				txtSenha.PasswordChar = '\0';
			}
		}
		void LblCadastrarLinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			    TelaCadastro cadastro = new TelaCadastro();
				cadastro.Show();
				
				this.Hide();
		}
		void TxtUsuarioTextChanged(object sender, EventArgs e)
		{
	
		}
		void MainFormLoad(object sender, EventArgs e)
		{
	
		}
		void MainFormFormClosed(object sender, FormClosedEventArgs e)
		{
			Application.Exit();
		}
	











		
	}
}

		
