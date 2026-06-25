/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 25/06/2026
 * Time: 09:23
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Atividade21
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblNumero;
		private System.Windows.Forms.TextBox txtNome;
		private System.Windows.Forms.Button btnVerificarUsuario;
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
			this.txtNome = new System.Windows.Forms.TextBox();
			this.btnVerificarUsuario = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.lblMostrarResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lblNumero
			// 
			this.lblNumero.AutoSize = true;
			this.lblNumero.Location = new System.Drawing.Point(12, 27);
			this.lblNumero.Name = "lblNumero";
			this.lblNumero.Size = new System.Drawing.Size(127, 23);
			this.lblNumero.TabIndex = 0;
			this.lblNumero.Text = "Digite seu nome:";
			// 
			// txtNome
			// 
			this.txtNome.Location = new System.Drawing.Point(145, 21);
			this.txtNome.Name = "txtNome";
			this.txtNome.Size = new System.Drawing.Size(100, 29);
			this.txtNome.TabIndex = 1;
			// 
			// btnVerificarUsuario
			// 
			this.btnVerificarUsuario.AutoSize = true;
			this.btnVerificarUsuario.Location = new System.Drawing.Point(54, 90);
			this.btnVerificarUsuario.Name = "btnVerificarUsuario";
			this.btnVerificarUsuario.Size = new System.Drawing.Size(134, 33);
			this.btnVerificarUsuario.TabIndex = 2;
			this.btnVerificarUsuario.Text = "Verificar Usuario";
			this.btnVerificarUsuario.UseVisualStyleBackColor = true;
			this.btnVerificarUsuario.Click += new System.EventHandler(this.BtnVerificarUsuarioClick);
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(12, 151);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(100, 23);
			this.lblResultado.TabIndex = 3;
			this.lblResultado.Text = "Resultado:";
			// 
			// lblMostrarResultado
			// 
			this.lblMostrarResultado.AutoSize = true;
			this.lblMostrarResultado.Location = new System.Drawing.Point(99, 151);
			this.lblMostrarResultado.Name = "lblMostrarResultado";
			this.lblMostrarResultado.Size = new System.Drawing.Size(40, 23);
			this.lblMostrarResultado.TabIndex = 4;
			this.lblMostrarResultado.Text = "------";
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.ClientSize = new System.Drawing.Size(374, 343);
			this.Controls.Add(this.lblMostrarResultado);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.btnVerificarUsuario);
			this.Controls.Add(this.txtNome);
			this.Controls.Add(this.lblNumero);
			this.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Reconhecimento de usuário";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
