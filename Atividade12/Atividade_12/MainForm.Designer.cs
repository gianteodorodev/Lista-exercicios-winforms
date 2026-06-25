/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 24/06/2026
 * Time: 09:49
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Atividade_12
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lbltitulo;
		private System.Windows.Forms.Label lblnumero;
		private System.Windows.Forms.Button btnverificar;
		private System.Windows.Forms.TextBox txtnumero;
		private System.Windows.Forms.Label lblresultado;
		private System.Windows.Forms.Label lblverificado;
		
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
			this.btnverificar = new System.Windows.Forms.Button();
			this.txtnumero = new System.Windows.Forms.TextBox();
			this.lblresultado = new System.Windows.Forms.Label();
			this.lblverificado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lbltitulo
			// 
			this.lbltitulo.AutoSize = true;
			this.lbltitulo.Font = new System.Drawing.Font("Arial", 18F);
			this.lbltitulo.Location = new System.Drawing.Point(74, 33);
			this.lbltitulo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lbltitulo.Name = "lbltitulo";
			this.lbltitulo.Size = new System.Drawing.Size(151, 27);
			this.lbltitulo.TabIndex = 0;
			this.lbltitulo.Text = "Par ou Ímpar";
			// 
			// lblnumero
			// 
			this.lblnumero.AutoSize = true;
			this.lblnumero.Location = new System.Drawing.Point(48, 117);
			this.lblnumero.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblnumero.Name = "lblnumero";
			this.lblnumero.Size = new System.Drawing.Size(135, 18);
			this.lblnumero.TabIndex = 1;
			this.lblnumero.Text = "Digite um número:";
			// 
			// btnverificar
			// 
			this.btnverificar.AutoSize = true;
			this.btnverificar.Font = new System.Drawing.Font("Arial", 18F);
			this.btnverificar.Location = new System.Drawing.Point(59, 159);
			this.btnverificar.Margin = new System.Windows.Forms.Padding(4);
			this.btnverificar.Name = "btnverificar";
			this.btnverificar.Size = new System.Drawing.Size(247, 99);
			this.btnverificar.TabIndex = 2;
			this.btnverificar.Text = "Verificar";
			this.btnverificar.UseVisualStyleBackColor = true;
			this.btnverificar.Click += new System.EventHandler(this.BtnverificarClick);
			// 
			// txtnumero
			// 
			this.txtnumero.Location = new System.Drawing.Point(225, 114);
			this.txtnumero.Margin = new System.Windows.Forms.Padding(4);
			this.txtnumero.Name = "txtnumero";
			this.txtnumero.Size = new System.Drawing.Size(81, 26);
			this.txtnumero.TabIndex = 3;
			// 
			// lblresultado
			// 
			this.lblresultado.AutoSize = true;
			this.lblresultado.Location = new System.Drawing.Point(24, 281);
			this.lblresultado.Name = "lblresultado";
			this.lblresultado.Size = new System.Drawing.Size(86, 18);
			this.lblresultado.TabIndex = 4;
			this.lblresultado.Text = "Resultado: ";
			// 
			// lblverificado
			// 
			this.lblverificado.AutoSize = true;
			this.lblverificado.Location = new System.Drawing.Point(116, 281);
			this.lblverificado.Name = "lblverificado";
			this.lblverificado.Size = new System.Drawing.Size(206, 18);
			this.lblverificado.TabIndex = 5;
			this.lblverificado.Text = "______________________";
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.ClientSize = new System.Drawing.Size(383, 361);
			this.Controls.Add(this.lblverificado);
			this.Controls.Add(this.lblresultado);
			this.Controls.Add(this.txtnumero);
			this.Controls.Add(this.btnverificar);
			this.Controls.Add(this.lblnumero);
			this.Controls.Add(this.lbltitulo);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "MainForm";
			this.Text = "Atividade_12";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
