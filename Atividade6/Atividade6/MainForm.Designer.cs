/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 18/06/2026
 * Time: 10:37
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Atividade6
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblNumero;
		private System.Windows.Forms.TextBox txtNumero;
		private System.Windows.Forms.Button btnVerificarDivisibilidade;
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
			this.txtNumero = new System.Windows.Forms.TextBox();
			this.btnVerificarDivisibilidade = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.lblMostrarResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lblNumero
			// 
			this.lblNumero.AutoSize = true;
			this.lblNumero.Location = new System.Drawing.Point(12, 46);
			this.lblNumero.Name = "lblNumero";
			this.lblNumero.Size = new System.Drawing.Size(156, 25);
			this.lblNumero.TabIndex = 0;
			this.lblNumero.Text = "Digite um número:";
			// 
			// txtNumero
			// 
			this.txtNumero.Location = new System.Drawing.Point(199, 39);
			this.txtNumero.Name = "txtNumero";
			this.txtNumero.Size = new System.Drawing.Size(100, 32);
			this.txtNumero.TabIndex = 1;
			// 
			// btnVerificarDivisibilidade
			// 
			this.btnVerificarDivisibilidade.AutoSize = true;
			this.btnVerificarDivisibilidade.Location = new System.Drawing.Point(72, 122);
			this.btnVerificarDivisibilidade.Name = "btnVerificarDivisibilidade";
			this.btnVerificarDivisibilidade.Size = new System.Drawing.Size(196, 35);
			this.btnVerificarDivisibilidade.TabIndex = 2;
			this.btnVerificarDivisibilidade.Text = "Verificar Divisibilidade";
			this.btnVerificarDivisibilidade.UseVisualStyleBackColor = true;
			this.btnVerificarDivisibilidade.Click += new System.EventHandler(this.BtnVerificarDivisibilidadeClick);
			// 
			// lblResultado
			// 
			this.lblResultado.AutoSize = true;
			this.lblResultado.Location = new System.Drawing.Point(21, 190);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(97, 25);
			this.lblResultado.TabIndex = 3;
			this.lblResultado.Text = "Resultado:";
			// 
			// lblMostrarResultado
			// 
			this.lblMostrarResultado.AutoSize = true;
			this.lblMostrarResultado.Location = new System.Drawing.Point(159, 192);
			this.lblMostrarResultado.Name = "lblMostrarResultado";
			this.lblMostrarResultado.Size = new System.Drawing.Size(42, 25);
			this.lblMostrarResultado.TabIndex = 4;
			this.lblMostrarResultado.Text = "-----";
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.ClientSize = new System.Drawing.Size(535, 357);
			this.Controls.Add(this.lblMostrarResultado);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.btnVerificarDivisibilidade);
			this.Controls.Add(this.txtNumero);
			this.Controls.Add(this.lblNumero);
			this.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Divisibilidade por 3 e por 7";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
