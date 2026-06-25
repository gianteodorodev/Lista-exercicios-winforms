using System;
using System.Drawing;
using System.Windows.Forms;

namespace TelaLogin
{
	public partial class TelaInicial : Form
	{
		public TelaInicial()
		{
			InitializeComponent();
		}
		void TelaInicialFormClosed(object sender, FormClosedEventArgs e)
		{
			Application.Exit();
		}
	}
}
