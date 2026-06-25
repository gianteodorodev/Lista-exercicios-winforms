/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 24/06/2026
 * Time: 09:27
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Atividade13
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblIdade;
		private System.Windows.Forms.TextBox txtIdade;
		private System.Windows.Forms.Label lblCarteira;
		private System.Windows.Forms.TextBox txtCarteira;
		private System.Windows.Forms.Button btnVerificarDirecao;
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
			this.lblIdade = new System.Windows.Forms.Label();
			this.txtIdade = new System.Windows.Forms.TextBox();
			this.lblCarteira = new System.Windows.Forms.Label();
			this.txtCarteira = new System.Windows.Forms.TextBox();
			this.btnVerificarDirecao = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.lblMostrarResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lblIdade
			// 
			this.lblIdade.AutoSize = true;
			this.lblIdade.Location = new System.Drawing.Point(12, 18);
			this.lblIdade.Name = "lblIdade";
			this.lblIdade.Size = new System.Drawing.Size(54, 23);
			this.lblIdade.TabIndex = 0;
			this.lblIdade.Text = "Idade:";
			// 
			// txtIdade
			// 
			this.txtIdade.Location = new System.Drawing.Point(72, 12);
			this.txtIdade.Name = "txtIdade";
			this.txtIdade.Size = new System.Drawing.Size(100, 29);
			this.txtIdade.TabIndex = 1;
			// 
			// lblCarteira
			// 
			this.lblCarteira.AutoSize = true;
			this.lblCarteira.Location = new System.Drawing.Point(12, 60);
			this.lblCarteira.Name = "lblCarteira";
			this.lblCarteira.Size = new System.Drawing.Size(281, 23);
			this.lblCarteira.TabIndex = 2;
			this.lblCarteira.Text = "Possui carteira de motorista? (sim/nao)";
			// 
			// txtCarteira
			// 
			this.txtCarteira.Location = new System.Drawing.Point(299, 54);
			this.txtCarteira.Name = "txtCarteira";
			this.txtCarteira.Size = new System.Drawing.Size(100, 29);
			this.txtCarteira.TabIndex = 3;
			// 
			// btnVerificarDirecao
			// 
			this.btnVerificarDirecao.AutoSize = true;
			this.btnVerificarDirecao.Location = new System.Drawing.Point(138, 139);
			this.btnVerificarDirecao.Name = "btnVerificarDirecao";
			this.btnVerificarDirecao.Size = new System.Drawing.Size(132, 33);
			this.btnVerificarDirecao.TabIndex = 4;
			this.btnVerificarDirecao.Text = "Verificar direção";
			this.btnVerificarDirecao.UseVisualStyleBackColor = true;
			this.btnVerificarDirecao.Click += new System.EventHandler(this.BtnVerificarDirecaoClick);
			// 
			// lblResultado
			// 
			this.lblResultado.AutoSize = true;
			this.lblResultado.Location = new System.Drawing.Point(12, 196);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(86, 23);
			this.lblResultado.TabIndex = 5;
			this.lblResultado.Text = "Resultado:";
			// 
			// lblMostrarResultado
			// 
			this.lblMostrarResultado.AutoSize = true;
			this.lblMostrarResultado.Location = new System.Drawing.Point(104, 196);
			this.lblMostrarResultado.Name = "lblMostrarResultado";
			this.lblMostrarResultado.Size = new System.Drawing.Size(45, 23);
			this.lblMostrarResultado.TabIndex = 6;
			this.lblMostrarResultado.Text = "-------";
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.ClientSize = new System.Drawing.Size(466, 335);
			this.Controls.Add(this.lblMostrarResultado);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.btnVerificarDirecao);
			this.Controls.Add(this.txtCarteira);
			this.Controls.Add(this.lblCarteira);
			this.Controls.Add(this.txtIdade);
			this.Controls.Add(this.lblIdade);
			this.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.Name = "MainForm";
			this.Text = "Permissão para Dirigir";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
