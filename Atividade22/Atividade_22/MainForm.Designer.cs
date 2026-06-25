/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 25/06/2026
 * Time: 10:06
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Atividade_22
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lbltitulo;
		private System.Windows.Forms.Label lblnumero;
		private System.Windows.Forms.Label lblverificado;
		private System.Windows.Forms.TextBox txtnumero;
		private System.Windows.Forms.Button btnverificar;
		private System.Windows.Forms.Label lblverificacao;
		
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
			this.lbltitulo = new System.Windows.Forms.Label();
			this.lblnumero = new System.Windows.Forms.Label();
			this.lblverificado = new System.Windows.Forms.Label();
			this.txtnumero = new System.Windows.Forms.TextBox();
			this.btnverificar = new System.Windows.Forms.Button();
			this.lblverificacao = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lbltitulo
			// 
			this.lbltitulo.AutoSize = true;
			this.lbltitulo.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lbltitulo.Location = new System.Drawing.Point(157, 29);
			this.lbltitulo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lbltitulo.Name = "lbltitulo";
			this.lbltitulo.Size = new System.Drawing.Size(250, 27);
			this.lbltitulo.TabIndex = 0;
			this.lbltitulo.Text = "Verificação de número";
			// 
			// lblnumero
			// 
			this.lblnumero.AutoSize = true;
			this.lblnumero.Location = new System.Drawing.Point(51, 107);
			this.lblnumero.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblnumero.Name = "lblnumero";
			this.lblnumero.Size = new System.Drawing.Size(234, 18);
			this.lblnumero.TabIndex = 1;
			this.lblnumero.Text = "Digite um número para verificar: ";
			// 
			// lblverificado
			// 
			this.lblverificado.AutoSize = true;
			this.lblverificado.Location = new System.Drawing.Point(51, 318);
			this.lblverificado.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblverificado.Name = "lblverificado";
			this.lblverificado.Size = new System.Drawing.Size(82, 18);
			this.lblverificado.TabIndex = 2;
			this.lblverificado.Text = "Resultado:";
			// 
			// txtnumero
			// 
			this.txtnumero.Location = new System.Drawing.Point(283, 104);
			this.txtnumero.Name = "txtnumero";
			this.txtnumero.Size = new System.Drawing.Size(100, 26);
			this.txtnumero.TabIndex = 3;
			// 
			// btnverificar
			// 
			this.btnverificar.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnverificar.Location = new System.Drawing.Point(195, 168);
			this.btnverificar.Name = "btnverificar";
			this.btnverificar.Size = new System.Drawing.Size(139, 121);
			this.btnverificar.TabIndex = 4;
			this.btnverificar.Text = "Verificar";
			this.btnverificar.UseVisualStyleBackColor = true;
			this.btnverificar.Click += new System.EventHandler(this.BtnverificarClick);
			// 
			// lblverificacao
			// 
			this.lblverificacao.AutoSize = true;
			this.lblverificacao.Location = new System.Drawing.Point(140, 318);
			this.lblverificacao.Name = "lblverificacao";
			this.lblverificacao.Size = new System.Drawing.Size(152, 18);
			this.lblverificacao.TabIndex = 5;
			this.lblverificacao.Text = "________________";
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(578, 453);
			this.Controls.Add(this.lblverificacao);
			this.Controls.Add(this.btnverificar);
			this.Controls.Add(this.txtnumero);
			this.Controls.Add(this.lblverificado);
			this.Controls.Add(this.lblnumero);
			this.Controls.Add(this.lbltitulo);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4);
			this.Name = "MainForm";
			this.Text = "Atividade_22";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
