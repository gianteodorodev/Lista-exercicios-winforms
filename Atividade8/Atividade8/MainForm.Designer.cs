/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 22/06/2026
 * Time: 10:29
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Atividade8
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblNumero1;
		private System.Windows.Forms.Label lblNumero2;
		private System.Windows.Forms.Label lblNumero3;
		private System.Windows.Forms.TextBox txtNumero1;
		private System.Windows.Forms.TextBox txtNumero2;
		private System.Windows.Forms.TextBox txtNumero3;
		private System.Windows.Forms.Button btnEncontrarMaior;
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
			this.lblNumero1 = new System.Windows.Forms.Label();
			this.lblNumero2 = new System.Windows.Forms.Label();
			this.lblNumero3 = new System.Windows.Forms.Label();
			this.txtNumero1 = new System.Windows.Forms.TextBox();
			this.txtNumero2 = new System.Windows.Forms.TextBox();
			this.txtNumero3 = new System.Windows.Forms.TextBox();
			this.btnEncontrarMaior = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.lblMostrarResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lblNumero1
			// 
			this.lblNumero1.AutoSize = true;
			this.lblNumero1.Location = new System.Drawing.Point(117, 66);
			this.lblNumero1.Name = "lblNumero1";
			this.lblNumero1.Size = new System.Drawing.Size(163, 25);
			this.lblNumero1.TabIndex = 0;
			this.lblNumero1.Text = "Digite o 1º número:";
			// 
			// lblNumero2
			// 
			this.lblNumero2.AutoSize = true;
			this.lblNumero2.Location = new System.Drawing.Point(117, 113);
			this.lblNumero2.Name = "lblNumero2";
			this.lblNumero2.Size = new System.Drawing.Size(163, 25);
			this.lblNumero2.TabIndex = 1;
			this.lblNumero2.Text = "Digite o 2º número:";
			// 
			// lblNumero3
			// 
			this.lblNumero3.AutoSize = true;
			this.lblNumero3.Location = new System.Drawing.Point(117, 159);
			this.lblNumero3.Name = "lblNumero3";
			this.lblNumero3.Size = new System.Drawing.Size(163, 25);
			this.lblNumero3.TabIndex = 2;
			this.lblNumero3.Text = "Digite o 3º número:";
			// 
			// txtNumero1
			// 
			this.txtNumero1.Location = new System.Drawing.Point(286, 59);
			this.txtNumero1.Name = "txtNumero1";
			this.txtNumero1.Size = new System.Drawing.Size(100, 32);
			this.txtNumero1.TabIndex = 3;
			// 
			// txtNumero2
			// 
			this.txtNumero2.Location = new System.Drawing.Point(286, 106);
			this.txtNumero2.Name = "txtNumero2";
			this.txtNumero2.Size = new System.Drawing.Size(100, 32);
			this.txtNumero2.TabIndex = 4;
			// 
			// txtNumero3
			// 
			this.txtNumero3.Location = new System.Drawing.Point(286, 152);
			this.txtNumero3.Name = "txtNumero3";
			this.txtNumero3.Size = new System.Drawing.Size(100, 32);
			this.txtNumero3.TabIndex = 5;
			// 
			// btnEncontrarMaior
			// 
			this.btnEncontrarMaior.AutoSize = true;
			this.btnEncontrarMaior.Location = new System.Drawing.Point(180, 217);
			this.btnEncontrarMaior.Name = "btnEncontrarMaior";
			this.btnEncontrarMaior.Size = new System.Drawing.Size(148, 35);
			this.btnEncontrarMaior.TabIndex = 6;
			this.btnEncontrarMaior.Text = "Encontrar Maior";
			this.btnEncontrarMaior.UseVisualStyleBackColor = true;
			this.btnEncontrarMaior.Click += new System.EventHandler(this.BtnEncontrarMaiorClick);
			// 
			// lblResultado
			// 
			this.lblResultado.AutoSize = true;
			this.lblResultado.Location = new System.Drawing.Point(117, 274);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(97, 25);
			this.lblResultado.TabIndex = 7;
			this.lblResultado.Text = "Resultado:";
			// 
			// lblMostrarResultado
			// 
			this.lblMostrarResultado.AutoSize = true;
			this.lblMostrarResultado.Location = new System.Drawing.Point(220, 274);
			this.lblMostrarResultado.Name = "lblMostrarResultado";
			this.lblMostrarResultado.Size = new System.Drawing.Size(0, 25);
			this.lblMostrarResultado.TabIndex = 8;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.ClientSize = new System.Drawing.Size(485, 385);
			this.Controls.Add(this.lblMostrarResultado);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.btnEncontrarMaior);
			this.Controls.Add(this.txtNumero3);
			this.Controls.Add(this.txtNumero2);
			this.Controls.Add(this.txtNumero1);
			this.Controls.Add(this.lblNumero3);
			this.Controls.Add(this.lblNumero2);
			this.Controls.Add(this.lblNumero1);
			this.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Maior entre Três Números";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
