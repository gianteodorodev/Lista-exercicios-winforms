/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 16/06/2026
 * Time: 11:06
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Atividade2
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblNome;
		private System.Windows.Forms.TextBox txtNome;
		private System.Windows.Forms.Label lblNota1;
		private System.Windows.Forms.TextBox txtNota1;
		private System.Windows.Forms.Label lblNota2;
		private System.Windows.Forms.TextBox txtNota2;
		private System.Windows.Forms.Label lblNota3;
		private System.Windows.Forms.TextBox txtNota3;
		private System.Windows.Forms.Button btnCalcularMedia;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.Label lblMostrarResultado;
		private System.Windows.Forms.Label lblTotal;
		private System.Windows.Forms.Label lblMostrarTotal;
		private System.Windows.Forms.Button btnLimpar;
		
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
			this.lblNota1 = new System.Windows.Forms.Label();
			this.txtNota1 = new System.Windows.Forms.TextBox();
			this.lblNota2 = new System.Windows.Forms.Label();
			this.txtNota2 = new System.Windows.Forms.TextBox();
			this.lblNota3 = new System.Windows.Forms.Label();
			this.txtNota3 = new System.Windows.Forms.TextBox();
			this.btnCalcularMedia = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.lblMostrarResultado = new System.Windows.Forms.Label();
			this.lblTotal = new System.Windows.Forms.Label();
			this.lblMostrarTotal = new System.Windows.Forms.Label();
			this.btnLimpar = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lblNome
			// 
			this.lblNome.AutoSize = true;
			this.lblNome.Location = new System.Drawing.Point(32, 35);
			this.lblNome.Name = "lblNome";
			this.lblNome.Size = new System.Drawing.Size(102, 20);
			this.lblNome.TabIndex = 0;
			this.lblNome.Text = "Nome do Aluno:";
			// 
			// txtNome
			// 
			this.txtNome.Location = new System.Drawing.Point(245, 29);
			this.txtNome.Name = "txtNome";
			this.txtNome.Size = new System.Drawing.Size(100, 26);
			this.txtNome.TabIndex = 1;
			// 
			// lblNota1
			// 
			this.lblNota1.AutoSize = true;
			this.lblNota1.Location = new System.Drawing.Point(32, 67);
			this.lblNota1.Name = "lblNota1";
			this.lblNota1.Size = new System.Drawing.Size(51, 20);
			this.lblNota1.TabIndex = 2;
			this.lblNota1.Text = "Nota 1:";
			// 
			// txtNota1
			// 
			this.txtNota1.Location = new System.Drawing.Point(245, 61);
			this.txtNota1.Name = "txtNota1";
			this.txtNota1.Size = new System.Drawing.Size(100, 26);
			this.txtNota1.TabIndex = 3;
			// 
			// lblNota2
			// 
			this.lblNota2.AutoSize = true;
			this.lblNota2.Location = new System.Drawing.Point(32, 99);
			this.lblNota2.Name = "lblNota2";
			this.lblNota2.Size = new System.Drawing.Size(51, 20);
			this.lblNota2.TabIndex = 4;
			this.lblNota2.Text = "Nota 2:";
			// 
			// txtNota2
			// 
			this.txtNota2.Location = new System.Drawing.Point(245, 93);
			this.txtNota2.Name = "txtNota2";
			this.txtNota2.Size = new System.Drawing.Size(100, 26);
			this.txtNota2.TabIndex = 5;
			// 
			// lblNota3
			// 
			this.lblNota3.AutoSize = true;
			this.lblNota3.Location = new System.Drawing.Point(32, 131);
			this.lblNota3.Name = "lblNota3";
			this.lblNota3.Size = new System.Drawing.Size(51, 20);
			this.lblNota3.TabIndex = 6;
			this.lblNota3.Text = "Nota 3:";
			// 
			// txtNota3
			// 
			this.txtNota3.Location = new System.Drawing.Point(245, 125);
			this.txtNota3.Name = "txtNota3";
			this.txtNota3.Size = new System.Drawing.Size(100, 26);
			this.txtNota3.TabIndex = 7;
			// 
			// btnCalcularMedia
			// 
			this.btnCalcularMedia.AutoSize = true;
			this.btnCalcularMedia.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnCalcularMedia.Location = new System.Drawing.Point(109, 203);
			this.btnCalcularMedia.Name = "btnCalcularMedia";
			this.btnCalcularMedia.Size = new System.Drawing.Size(140, 35);
			this.btnCalcularMedia.TabIndex = 8;
			this.btnCalcularMedia.Text = "Calcular Média";
			this.btnCalcularMedia.UseVisualStyleBackColor = true;
			this.btnCalcularMedia.Click += new System.EventHandler(this.BtnCalcularMediaClick);
			// 
			// lblResultado
			// 
			this.lblResultado.AutoSize = true;
			this.lblResultado.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblResultado.Location = new System.Drawing.Point(32, 267);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(97, 25);
			this.lblResultado.TabIndex = 9;
			this.lblResultado.Text = "Resultado:";
			// 
			// lblMostrarResultado
			// 
			this.lblMostrarResultado.AutoSize = true;
			this.lblMostrarResultado.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblMostrarResultado.Location = new System.Drawing.Point(152, 267);
			this.lblMostrarResultado.Name = "lblMostrarResultado";
			this.lblMostrarResultado.Size = new System.Drawing.Size(0, 25);
			this.lblMostrarResultado.TabIndex = 10;
			// 
			// lblTotal
			// 
			this.lblTotal.AutoSize = true;
			this.lblTotal.Location = new System.Drawing.Point(32, 164);
			this.lblTotal.Name = "lblTotal";
			this.lblTotal.Size = new System.Drawing.Size(42, 20);
			this.lblTotal.TabIndex = 11;
			this.lblTotal.Text = "Total:";
			// 
			// lblMostrarTotal
			// 
			this.lblMostrarTotal.AutoSize = true;
			this.lblMostrarTotal.Location = new System.Drawing.Point(245, 161);
			this.lblMostrarTotal.Name = "lblMostrarTotal";
			this.lblMostrarTotal.Size = new System.Drawing.Size(0, 20);
			this.lblMostrarTotal.TabIndex = 12;
			// 
			// btnLimpar
			// 
			this.btnLimpar.AutoSize = true;
			this.btnLimpar.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnLimpar.Location = new System.Drawing.Point(109, 315);
			this.btnLimpar.Name = "btnLimpar";
			this.btnLimpar.Size = new System.Drawing.Size(143, 35);
			this.btnLimpar.TabIndex = 13;
			this.btnLimpar.Text = "Limpar campos";
			this.btnLimpar.UseVisualStyleBackColor = true;
			this.btnLimpar.Click += new System.EventHandler(this.BtnLimparClick);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.ClientSize = new System.Drawing.Size(393, 362);
			this.Controls.Add(this.btnLimpar);
			this.Controls.Add(this.lblMostrarTotal);
			this.Controls.Add(this.lblTotal);
			this.Controls.Add(this.lblMostrarResultado);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.btnCalcularMedia);
			this.Controls.Add(this.txtNota3);
			this.Controls.Add(this.lblNota3);
			this.Controls.Add(this.txtNota2);
			this.Controls.Add(this.lblNota2);
			this.Controls.Add(this.txtNota1);
			this.Controls.Add(this.lblNota1);
			this.Controls.Add(this.txtNome);
			this.Controls.Add(this.lblNome);
			this.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Calculo de Média";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
