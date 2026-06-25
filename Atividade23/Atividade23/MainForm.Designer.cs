/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 25/06/2026
 * Time: 10:01
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Atividade23
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblMembroAtivo;
		private System.Windows.Forms.TextBox txtMembroAtivo;
		private System.Windows.Forms.Button btnVerificarClube;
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
			this.lblMembroAtivo = new System.Windows.Forms.Label();
			this.txtMembroAtivo = new System.Windows.Forms.TextBox();
			this.btnVerificarClube = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.lblMostrarResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lblMembroAtivo
			// 
			this.lblMembroAtivo.AutoSize = true;
			this.lblMembroAtivo.Location = new System.Drawing.Point(12, 32);
			this.lblMembroAtivo.Name = "lblMembroAtivo";
			this.lblMembroAtivo.Size = new System.Drawing.Size(309, 23);
			this.lblMembroAtivo.TabIndex = 0;
			this.lblMembroAtivo.Text = "Você não é um membro inativo? (sim/nao):";
			// 
			// txtMembroAtivo
			// 
			this.txtMembroAtivo.Location = new System.Drawing.Point(327, 26);
			this.txtMembroAtivo.Name = "txtMembroAtivo";
			this.txtMembroAtivo.Size = new System.Drawing.Size(100, 29);
			this.txtMembroAtivo.TabIndex = 1;
			// 
			// btnVerificarClube
			// 
			this.btnVerificarClube.AutoSize = true;
			this.btnVerificarClube.Location = new System.Drawing.Point(147, 89);
			this.btnVerificarClube.Name = "btnVerificarClube";
			this.btnVerificarClube.Size = new System.Drawing.Size(142, 33);
			this.btnVerificarClube.TabIndex = 2;
			this.btnVerificarClube.Text = "Verificar inscrição";
			this.btnVerificarClube.UseVisualStyleBackColor = true;
			this.btnVerificarClube.Click += new System.EventHandler(this.BtnVerificarClubeClick);
			// 
			// lblResultado
			// 
			this.lblResultado.AutoSize = true;
			this.lblResultado.Location = new System.Drawing.Point(12, 138);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(86, 23);
			this.lblResultado.TabIndex = 3;
			this.lblResultado.Text = "Resultado:";
			// 
			// lblMostrarResultado
			// 
			this.lblMostrarResultado.AutoSize = true;
			this.lblMostrarResultado.Location = new System.Drawing.Point(104, 138);
			this.lblMostrarResultado.Name = "lblMostrarResultado";
			this.lblMostrarResultado.Size = new System.Drawing.Size(30, 23);
			this.lblMostrarResultado.TabIndex = 4;
			this.lblMostrarResultado.Text = "----";
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.ClientSize = new System.Drawing.Size(499, 372);
			this.Controls.Add(this.lblMostrarResultado);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.btnVerificarClube);
			this.Controls.Add(this.txtMembroAtivo);
			this.Controls.Add(this.lblMembroAtivo);
			this.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Clube de benefícios";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
