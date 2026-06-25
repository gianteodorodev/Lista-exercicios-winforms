/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 24/06/2026
 * Time: 11:30
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Atividade15
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblDiploma;
		private System.Windows.Forms.TextBox txtDiploma;
		private System.Windows.Forms.Label lblIdade;
		private System.Windows.Forms.TextBox txtIdade;
		private System.Windows.Forms.Button btnVerificarVaga;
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
			this.lblDiploma = new System.Windows.Forms.Label();
			this.txtDiploma = new System.Windows.Forms.TextBox();
			this.lblIdade = new System.Windows.Forms.Label();
			this.txtIdade = new System.Windows.Forms.TextBox();
			this.btnVerificarVaga = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.lblMostrarResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lblDiploma
			// 
			this.lblDiploma.AutoSize = true;
			this.lblDiploma.Location = new System.Drawing.Point(21, 29);
			this.lblDiploma.Name = "lblDiploma";
			this.lblDiploma.Size = new System.Drawing.Size(328, 23);
			this.lblDiploma.TabIndex = 0;
			this.lblDiploma.Text = "Possui diploma de ensino superior? (sim/nao)";
			// 
			// txtDiploma
			// 
			this.txtDiploma.Location = new System.Drawing.Point(355, 23);
			this.txtDiploma.Name = "txtDiploma";
			this.txtDiploma.Size = new System.Drawing.Size(100, 29);
			this.txtDiploma.TabIndex = 1;
			// 
			// lblIdade
			// 
			this.lblIdade.AutoSize = true;
			this.lblIdade.Location = new System.Drawing.Point(21, 68);
			this.lblIdade.Name = "lblIdade";
			this.lblIdade.Size = new System.Drawing.Size(125, 23);
			this.lblIdade.TabIndex = 2;
			this.lblIdade.Text = "Qual sua idade?";
			// 
			// txtIdade
			// 
			this.txtIdade.Location = new System.Drawing.Point(152, 62);
			this.txtIdade.Name = "txtIdade";
			this.txtIdade.Size = new System.Drawing.Size(100, 29);
			this.txtIdade.TabIndex = 3;
			// 
			// btnVerificarVaga
			// 
			this.btnVerificarVaga.AutoSize = true;
			this.btnVerificarVaga.Location = new System.Drawing.Point(184, 138);
			this.btnVerificarVaga.Name = "btnVerificarVaga";
			this.btnVerificarVaga.Size = new System.Drawing.Size(165, 33);
			this.btnVerificarVaga.TabIndex = 4;
			this.btnVerificarVaga.Text = "Verificar Qualificação";
			this.btnVerificarVaga.UseVisualStyleBackColor = true;
			this.btnVerificarVaga.Click += new System.EventHandler(this.BtnVerificarVagaClick);
			// 
			// lblResultado
			// 
			this.lblResultado.AutoSize = true;
			this.lblResultado.Location = new System.Drawing.Point(21, 199);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(84, 23);
			this.lblResultado.TabIndex = 5;
			this.lblResultado.Text = "Resultado:";
			// 
			// lblMostrarResultado
			// 
			this.lblMostrarResultado.AutoSize = true;
			this.lblMostrarResultado.Location = new System.Drawing.Point(111, 199);
			this.lblMostrarResultado.Name = "lblMostrarResultado";
			this.lblMostrarResultado.Size = new System.Drawing.Size(0, 23);
			this.lblMostrarResultado.TabIndex = 6;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.ClientSize = new System.Drawing.Size(544, 331);
			this.Controls.Add(this.lblMostrarResultado);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.btnVerificarVaga);
			this.Controls.Add(this.txtIdade);
			this.Controls.Add(this.lblIdade);
			this.Controls.Add(this.txtDiploma);
			this.Controls.Add(this.lblDiploma);
			this.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Atividade15";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
