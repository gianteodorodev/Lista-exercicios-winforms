using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Atividade_18
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
			
			
			
		}
		void BtnprepararClick(object sender, EventArgs e)
		{
			Cafeteria cafeteria = new Cafeteria();
			cafeteria.Acucar = txtacucar.Text;
			cafeteria.Leite = txtleite.Text; 
			
			lblsaida.Text = cafeteria.PrepararCafe();
			
		}
	}
}
