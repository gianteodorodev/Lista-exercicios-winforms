/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 25/06/2026
 * Time: 10:53
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Atividade_24
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lbltitulo;
		private System.Windows.Forms.Label lblpalavra;
		private System.Windows.Forms.Label lblresultado;
		private System.Windows.Forms.TextBox txtpalavra;
		private System.Windows.Forms.Button btnverificar;
		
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
			this.lblpalavra = new System.Windows.Forms.Label();
			this.lblresultado = new System.Windows.Forms.Label();
			this.txtpalavra = new System.Windows.Forms.TextBox();
			this.btnverificar = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lbltitulo
			// 
			this.lbltitulo.AutoSize = true;
			this.lbltitulo.Font = new System.Drawing.Font("Arial", 18F);
			this.lbltitulo.Location = new System.Drawing.Point(81, 28);
			this.lbltitulo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lbltitulo.Name = "lbltitulo";
			this.lbltitulo.Size = new System.Drawing.Size(267, 27);
			this.lbltitulo.TabIndex = 0;
			this.lbltitulo.Text = "Verificar palavras vazias";
			// 
			// lblpalavra
			// 
			this.lblpalavra.AutoSize = true;
			this.lblpalavra.Location = new System.Drawing.Point(20, 89);
			this.lblpalavra.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblpalavra.Name = "lblpalavra";
			this.lblpalavra.Size = new System.Drawing.Size(138, 18);
			this.lblpalavra.TabIndex = 1;
			this.lblpalavra.Text = "Digite uma palvra: ";
			// 
			// lblresultado
			// 
			this.lblresultado.AutoSize = true;
			this.lblresultado.Location = new System.Drawing.Point(115, 288);
			this.lblresultado.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblresultado.Name = "lblresultado";
			this.lblresultado.Size = new System.Drawing.Size(0, 18);
			this.lblresultado.TabIndex = 2;
			// 
			// txtpalavra
			// 
			this.txtpalavra.Location = new System.Drawing.Point(166, 86);
			this.txtpalavra.Margin = new System.Windows.Forms.Padding(4);
			this.txtpalavra.Name = "txtpalavra";
			this.txtpalavra.Size = new System.Drawing.Size(148, 26);
			this.txtpalavra.TabIndex = 3;
			// 
			// btnverificar
			// 
			this.btnverificar.AutoSize = true;
			this.btnverificar.Font = new System.Drawing.Font("Arial", 16F);
			this.btnverificar.Location = new System.Drawing.Point(145, 156);
			this.btnverificar.Margin = new System.Windows.Forms.Padding(4);
			this.btnverificar.Name = "btnverificar";
			this.btnverificar.Size = new System.Drawing.Size(179, 74);
			this.btnverificar.TabIndex = 4;
			this.btnverificar.Text = "VERIFICAR";
			this.btnverificar.UseVisualStyleBackColor = true;
			this.btnverificar.Click += new System.EventHandler(this.BtnverificarClick);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.ClientSize = new System.Drawing.Size(463, 361);
			this.Controls.Add(this.btnverificar);
			this.Controls.Add(this.txtpalavra);
			this.Controls.Add(this.lblresultado);
			this.Controls.Add(this.lblpalavra);
			this.Controls.Add(this.lbltitulo);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "MainForm";
			this.Text = "Atividade_24";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
