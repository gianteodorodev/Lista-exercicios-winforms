/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 25/06/2026
 * Time: 08:22
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Atividade16
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblNome;
		private System.Windows.Forms.TextBox txtNome;
		private System.Windows.Forms.TextBox txtIdade;
		private System.Windows.Forms.Label lblIdade;
		private System.Windows.Forms.Button btnValidarAcesso;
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
			this.lblNome = new System.Windows.Forms.Label();
			this.txtNome = new System.Windows.Forms.TextBox();
			this.txtIdade = new System.Windows.Forms.TextBox();
			this.lblIdade = new System.Windows.Forms.Label();
			this.btnValidarAcesso = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.lblMostrarResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lblNome
			// 
			this.lblNome.AutoSize = true;
			this.lblNome.Location = new System.Drawing.Point(12, 28);
			this.lblNome.Name = "lblNome";
			this.lblNome.Size = new System.Drawing.Size(56, 23);
			this.lblNome.TabIndex = 0;
			this.lblNome.Text = "Nome:";
			// 
			// txtNome
			// 
			this.txtNome.Location = new System.Drawing.Point(83, 22);
			this.txtNome.Name = "txtNome";
			this.txtNome.Size = new System.Drawing.Size(100, 29);
			this.txtNome.TabIndex = 1;
			// 
			// txtIdade
			// 
			this.txtIdade.Location = new System.Drawing.Point(83, 68);
			this.txtIdade.Name = "txtIdade";
			this.txtIdade.Size = new System.Drawing.Size(100, 29);
			this.txtIdade.TabIndex = 2;
			// 
			// lblIdade
			// 
			this.lblIdade.AutoSize = true;
			this.lblIdade.Location = new System.Drawing.Point(12, 74);
			this.lblIdade.Name = "lblIdade";
			this.lblIdade.Size = new System.Drawing.Size(54, 23);
			this.lblIdade.TabIndex = 3;
			this.lblIdade.Text = "Idade:";
			// 
			// btnValidarAcesso
			// 
			this.btnValidarAcesso.AutoSize = true;
			this.btnValidarAcesso.Location = new System.Drawing.Point(37, 127);
			this.btnValidarAcesso.Name = "btnValidarAcesso";
			this.btnValidarAcesso.Size = new System.Drawing.Size(125, 33);
			this.btnValidarAcesso.TabIndex = 4;
			this.btnValidarAcesso.Text = "Validar Acesso";
			this.btnValidarAcesso.UseVisualStyleBackColor = true;
			this.btnValidarAcesso.Click += new System.EventHandler(this.BtnValidarAcessoClick);
			// 
			// lblResultado
			// 
			this.lblResultado.AutoSize = true;
			this.lblResultado.Location = new System.Drawing.Point(12, 182);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(86, 23);
			this.lblResultado.TabIndex = 5;
			this.lblResultado.Text = "Resultado:";
			// 
			// lblMostrarResultado
			// 
			this.lblMostrarResultado.AutoSize = true;
			this.lblMostrarResultado.Location = new System.Drawing.Point(104, 182);
			this.lblMostrarResultado.Name = "lblMostrarResultado";
			this.lblMostrarResultado.Size = new System.Drawing.Size(0, 23);
			this.lblMostrarResultado.TabIndex = 6;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(375, 393);
			this.Controls.Add(this.lblMostrarResultado);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.btnValidarAcesso);
			this.Controls.Add(this.lblIdade);
			this.Controls.Add(this.txtIdade);
			this.Controls.Add(this.txtNome);
			this.Controls.Add(this.lblNome);
			this.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Validação de acesso por nome e idade";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
