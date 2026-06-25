/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 18/06/2026
 * Time: 11:31
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Atividade7
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblNumero;
		private System.Windows.Forms.TextBox txtnumero;
		private System.Windows.Forms.Button btnVerificarDivisores;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.Label lblMostrarResultado;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.lblNumero = new System.Windows.Forms.Label();
			this.txtnumero = new System.Windows.Forms.TextBox();
			this.btnVerificarDivisores = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.lblMostrarResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lblNumero
			// 
			this.lblNumero.AutoSize = true;
			this.lblNumero.Location = new System.Drawing.Point(47, 56);
			this.lblNumero.Name = "lblNumero";
			this.lblNumero.Size = new System.Drawing.Size(156, 25);
			this.lblNumero.TabIndex = 0;
			this.lblNumero.Text = "Digite um número:";
			// 
			// txtnumero
			// 
			this.txtnumero.Location = new System.Drawing.Point(225, 49);
			this.txtnumero.Name = "txtnumero";
			this.txtnumero.Size = new System.Drawing.Size(107, 32);
			this.txtnumero.TabIndex = 1;
			// 
			// btnVerificarDivisores
			// 
			this.btnVerificarDivisores.AutoSize = true;
			this.btnVerificarDivisores.Location = new System.Drawing.Point(121, 120);
			this.btnVerificarDivisores.Name = "btnVerificarDivisores";
			this.btnVerificarDivisores.Size = new System.Drawing.Size(165, 35);
			this.btnVerificarDivisores.TabIndex = 2;
			this.btnVerificarDivisores.Text = "Verificar Divisores";
			this.btnVerificarDivisores.UseVisualStyleBackColor = true;
			this.btnVerificarDivisores.Click += new System.EventHandler(this.BtnVerificarDivisoresClick);
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(47, 194);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(100, 23);
			this.lblResultado.TabIndex = 3;
			this.lblResultado.Text = "Resultado:";
			// 
			// lblMostrarResultado
			// 
			this.lblMostrarResultado.AutoSize = true;
			this.lblMostrarResultado.Location = new System.Drawing.Point(153, 194);
			this.lblMostrarResultado.Name = "lblMostrarResultado";
			this.lblMostrarResultado.Size = new System.Drawing.Size(54, 25);
			this.lblMostrarResultado.TabIndex = 4;
			this.lblMostrarResultado.Text = "-------";
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.ClientSize = new System.Drawing.Size(500, 424);
			this.Controls.Add(this.lblMostrarResultado);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.btnVerificarDivisores);
			this.Controls.Add(this.txtnumero);
			this.Controls.Add(this.lblNumero);
			this.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Divisibilidade por 10, 5 ou 2";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
