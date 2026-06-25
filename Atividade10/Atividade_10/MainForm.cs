using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Atividade_10
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
			
		}
		void BtnverificarClick(object sender, EventArgs e)
		{
			Aluno aluno= new Aluno();
			aluno.Classificacao= Convert.ToString(lblresultado.Text);
			aluno.Idade= int.Parse(txtidade.Text);
			
			string classificacao =  aluno.VerificarClassificacao();
			lblresultado.Text = "A classificação do aluno é " + classificacao;
		}
	}
}
