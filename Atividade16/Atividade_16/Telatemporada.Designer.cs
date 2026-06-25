/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 24/06/2026
 * Time: 11:56
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Atividade_16
{
	partial class Telatemporada
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lbltitulo;
		private System.Windows.Forms.Label lblAssinante;
		private System.Windows.Forms.Label lblAssistiu;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.Label lblresultadoverificado;
		private System.Windows.Forms.TextBox txtAssinante;
		private System.Windows.Forms.TextBox txtAssistiu;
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
			this.lblAssinante = new System.Windows.Forms.Label();
			this.lblAssistiu = new System.Windows.Forms.Label();
			this.lblResultado = new System.Windows.Forms.Label();
			this.lblresultadoverificado = new System.Windows.Forms.Label();
			this.txtAssinante = new System.Windows.Forms.TextBox();
			this.txtAssistiu = new System.Windows.Forms.TextBox();
			this.btnverificar = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lbltitulo
			// 
			this.lbltitulo.AutoSize = true;
			this.lbltitulo.Font = new System.Drawing.Font("Arial", 18F);
			this.lbltitulo.Location = new System.Drawing.Point(124, 29);
			this.lbltitulo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lbltitulo.Name = "lbltitulo";
			this.lbltitulo.Size = new System.Drawing.Size(318, 27);
			this.lbltitulo.TabIndex = 0;
			this.lbltitulo.Text = "Nova Temporada Disponível!";
			// 
			// lblAssinante
			// 
			this.lblAssinante.AutoSize = true;
			this.lblAssinante.Location = new System.Drawing.Point(29, 114);
			this.lblAssinante.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblAssinante.Name = "lblAssinante";
			this.lblAssinante.Size = new System.Drawing.Size(248, 18);
			this.lblAssinante.TabIndex = 1;
			this.lblAssinante.Text = "É assinante do serviço? (sim/não):";
			// 
			// lblAssistiu
			// 
			this.lblAssistiu.AutoSize = true;
			this.lblAssistiu.Location = new System.Drawing.Point(29, 204);
			this.lblAssistiu.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblAssistiu.Name = "lblAssistiu";
			this.lblAssistiu.Size = new System.Drawing.Size(273, 18);
			this.lblAssistiu.TabIndex = 2;
			this.lblAssistiu.Text = "Já assistiu à série anterior? (sim/não):";
			// 
			// lblResultado
			// 
			this.lblResultado.AutoSize = true;
			this.lblResultado.Location = new System.Drawing.Point(29, 349);
			this.lblResultado.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(82, 18);
			this.lblResultado.TabIndex = 3;
			this.lblResultado.Text = "Resultado:";
			// 
			// lblresultadoverificado
			// 
			this.lblresultadoverificado.AutoSize = true;
			this.lblresultadoverificado.Location = new System.Drawing.Point(109, 349);
			this.lblresultadoverificado.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblresultadoverificado.Name = "lblresultadoverificado";
			this.lblresultadoverificado.Size = new System.Drawing.Size(305, 18);
			this.lblresultadoverificado.TabIndex = 4;
			this.lblresultadoverificado.Text = "_________________________________";
			// 
			// txtAssinante
			// 
			this.txtAssinante.Location = new System.Drawing.Point(310, 111);
			this.txtAssinante.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtAssinante.Name = "txtAssinante";
			this.txtAssinante.Size = new System.Drawing.Size(148, 26);
			this.txtAssinante.TabIndex = 5;
			// 
			// txtAssistiu
			// 
			this.txtAssistiu.Location = new System.Drawing.Point(310, 201);
			this.txtAssistiu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtAssistiu.Name = "txtAssistiu";
			this.txtAssistiu.Size = new System.Drawing.Size(148, 26);
			this.txtAssistiu.TabIndex = 6;
			// 
			// btnverificar
			// 
			this.btnverificar.AutoSize = true;
			this.btnverificar.Location = new System.Drawing.Point(169, 258);
			this.btnverificar.Name = "btnverificar";
			this.btnverificar.Size = new System.Drawing.Size(176, 70);
			this.btnverificar.TabIndex = 7;
			this.btnverificar.Text = "VERIFICAR";
			this.btnverificar.UseVisualStyleBackColor = true;
			this.btnverificar.Click += new System.EventHandler(this.BtnverificarClick);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.ClientSize = new System.Drawing.Size(572, 436);
			this.Controls.Add(this.btnverificar);
			this.Controls.Add(this.txtAssistiu);
			this.Controls.Add(this.txtAssinante);
			this.Controls.Add(this.lblresultadoverificado);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.lblAssistiu);
			this.Controls.Add(this.lblAssinante);
			this.Controls.Add(this.lbltitulo);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "MainForm";
			this.Text = "Atividade_16";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
