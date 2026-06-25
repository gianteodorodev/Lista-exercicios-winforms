/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 22/06/2026
 * Time: 11:53
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Atividade9
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblNumero1;
		private System.Windows.Forms.TextBox txtNumero1;
		private System.Windows.Forms.Label lblNumero2;
		private System.Windows.Forms.TextBox txtNumero2;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtNumero3;
		private System.Windows.Forms.Button btnOrdenarDecrescente;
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
			this.txtNumero1 = new System.Windows.Forms.TextBox();
			this.lblNumero2 = new System.Windows.Forms.Label();
			this.txtNumero2 = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.txtNumero3 = new System.Windows.Forms.TextBox();
			this.btnOrdenarDecrescente = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.lblMostrarResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lblNumero1
			// 
			this.lblNumero1.AutoSize = true;
			this.lblNumero1.Location = new System.Drawing.Point(12, 40);
			this.lblNumero1.Name = "lblNumero1";
			this.lblNumero1.Size = new System.Drawing.Size(143, 23);
			this.lblNumero1.TabIndex = 0;
			this.lblNumero1.Text = "Digite o 1º número:";
			// 
			// txtNumero1
			// 
			this.txtNumero1.Location = new System.Drawing.Point(161, 34);
			this.txtNumero1.Name = "txtNumero1";
			this.txtNumero1.Size = new System.Drawing.Size(100, 29);
			this.txtNumero1.TabIndex = 1;
			// 
			// lblNumero2
			// 
			this.lblNumero2.AutoSize = true;
			this.lblNumero2.Location = new System.Drawing.Point(12, 84);
			this.lblNumero2.Name = "lblNumero2";
			this.lblNumero2.Size = new System.Drawing.Size(143, 23);
			this.lblNumero2.TabIndex = 2;
			this.lblNumero2.Text = "Digite o 2º número:";
			// 
			// txtNumero2
			// 
			this.txtNumero2.Location = new System.Drawing.Point(161, 78);
			this.txtNumero2.Name = "txtNumero2";
			this.txtNumero2.Size = new System.Drawing.Size(100, 29);
			this.txtNumero2.TabIndex = 3;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(12, 126);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(143, 23);
			this.label1.TabIndex = 4;
			this.label1.Text = "Digite o 3º número:";
			// 
			// txtNumero3
			// 
			this.txtNumero3.Location = new System.Drawing.Point(161, 126);
			this.txtNumero3.Name = "txtNumero3";
			this.txtNumero3.Size = new System.Drawing.Size(100, 29);
			this.txtNumero3.TabIndex = 5;
			// 
			// btnOrdenarDecrescente
			// 
			this.btnOrdenarDecrescente.AutoSize = true;
			this.btnOrdenarDecrescente.Location = new System.Drawing.Point(110, 178);
			this.btnOrdenarDecrescente.Name = "btnOrdenarDecrescente";
			this.btnOrdenarDecrescente.Size = new System.Drawing.Size(78, 33);
			this.btnOrdenarDecrescente.TabIndex = 6;
			this.btnOrdenarDecrescente.Text = "Ordenar";
			this.btnOrdenarDecrescente.UseVisualStyleBackColor = true;
			this.btnOrdenarDecrescente.Click += new System.EventHandler(this.BtnOrdenarDecrescenteClick);
			// 
			// lblResultado
			// 
			this.lblResultado.AutoSize = true;
			this.lblResultado.Location = new System.Drawing.Point(12, 231);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(155, 23);
			this.lblResultado.TabIndex = 7;
			this.lblResultado.Text = "Ordem Decrescente:";
			// 
			// lblMostrarResultado
			// 
			this.lblMostrarResultado.AutoSize = true;
			this.lblMostrarResultado.Location = new System.Drawing.Point(173, 231);
			this.lblMostrarResultado.Name = "lblMostrarResultado";
			this.lblMostrarResultado.Size = new System.Drawing.Size(30, 23);
			this.lblMostrarResultado.TabIndex = 8;
			this.lblMostrarResultado.Text = "----";
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.ClientSize = new System.Drawing.Size(397, 356);
			this.Controls.Add(this.lblMostrarResultado);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.btnOrdenarDecrescente);
			this.Controls.Add(this.txtNumero3);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.txtNumero2);
			this.Controls.Add(this.lblNumero2);
			this.Controls.Add(this.txtNumero1);
			this.Controls.Add(this.lblNumero1);
			this.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Três números em ordem decrescente ";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
