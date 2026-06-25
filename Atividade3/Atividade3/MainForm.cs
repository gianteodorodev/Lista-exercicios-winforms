using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Atividade2
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		void BtnCalcularMediaClick(object sender, EventArgs e)
		{
			// Definindo variavel e convertendo de string para número inteiro 
			string textoNota1 = txtNota1.Text;
			double nota1 = double.Parse(textoNota1);
			
			string textoNota2 = txtNota2.Text;
			double nota2 = double.Parse(textoNota2);
			
			string textoNota3 = txtNota3.Text;
			double nota3 = double.Parse(textoNota3);
			
			double total = (nota1 + nota2 + nota3) / 3;
			
			lblMostrarTotal.Text = total.ToString("F2");
			
			if (total >= 7)
			{
				lblMostrarResultado.Text = txtNome.Text + " está aprovado! ";
			}
			else if (total >= 5)
			{
				lblMostrarResultado.Text = txtNome.Text + " está de recuperação! ";
			}
			else 
			{
				lblMostrarResultado.Text = txtNome.Text + " está de reprovado! ";
			}
		}
		void BtnLimparClick(object sender, EventArgs e)
		{
			txtNome.Clear();
			txtNota1.Clear();
			txtNota2.Clear();
			txtNota3.Clear();
			lblMostrarTotal.Text = "";
			lblMostrarResultado.Text = "";
		}	
	}
}
