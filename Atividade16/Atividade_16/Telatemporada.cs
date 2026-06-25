using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Atividade_16
{
	public partial class Telatemporada : Form
	{
		public Telatemporada(){
			InitializeComponent();
		}
		void BtnverificarClick(object sender, EventArgs e)
		{
			Temporada temporada = new Temporada();
			temporada.Assinante = txtAssinante.Text;
			temporada.Assistiu = txtAssistiu.Text;
			
			string verificacao = temporada.VerificarNovaTemp();
			lblresultadoverificado.Text = "" + verificacao;
		}
		
	}
}
