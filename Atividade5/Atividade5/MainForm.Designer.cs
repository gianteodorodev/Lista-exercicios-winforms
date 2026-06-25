/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 18/06/2026
 * Time: 10:07
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Atividade5
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblNumero;
		private System.Windows.Forms.TextBox txtNumero;
		private System.Windows.Forms.Button btnClassificarNumero;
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
			this.lblNumero = new System.Windows.Forms.Label();
			this.txtNumero = new System.Windows.Forms.TextBox();
			this.btnClassificarNumero = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.lblMostrarResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lblNumero
			// 
			this.lblNumero.AutoSize = true;
			this.lblNumero.ForeColor = System.Drawing.SystemColors.Control;
			this.lblNumero.Location = new System.Drawing.Point(26, 48);
			this.lblNumero.Name = "lblNumero";
			this.lblNumero.Size = new System.Drawing.Size(156, 25);
			this.lblNumero.TabIndex = 0;
			this.lblNumero.Text = "Digite um número:";
			// 
			// txtNumero
			// 
			this.txtNumero.ForeColor = System.Drawing.SystemColors.InfoText;
			this.txtNumero.Location = new System.Drawing.Point(203, 45);
			this.txtNumero.Name = "txtNumero";
			this.txtNumero.Size = new System.Drawing.Size(100, 32);
			this.txtNumero.TabIndex = 1;
			// 
			// btnClassificarNumero
			// 
			this.btnClassificarNumero.AutoSize = true;
			this.btnClassificarNumero.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
			this.btnClassificarNumero.Location = new System.Drawing.Point(110, 114);
			this.btnClassificarNumero.Name = "btnClassificarNumero";
			this.btnClassificarNumero.Size = new System.Drawing.Size(104, 35);
			this.btnClassificarNumero.TabIndex = 2;
			this.btnClassificarNumero.Text = "Classificar";
			this.btnClassificarNumero.UseVisualStyleBackColor = true;
			this.btnClassificarNumero.Click += new System.EventHandler(this.BtnClassificarNumeroClick);
			this.btnClassificarNumero.Enter += new System.EventHandler(this.BtnClassificarNumeroEnter);
			// 
			// lblResultado
			// 
			this.lblResultado.AutoSize = true;
			this.lblResultado.ForeColor = System.Drawing.SystemColors.Control;
			this.lblResultado.Location = new System.Drawing.Point(52, 184);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(97, 25);
			this.lblResultado.TabIndex = 3;
			this.lblResultado.Text = "Resultado:";
			// 
			// lblMostrarResultado
			// 
			this.lblMostrarResultado.AutoSize = true;
			this.lblMostrarResultado.ForeColor = System.Drawing.SystemColors.Control;
			this.lblMostrarResultado.Location = new System.Drawing.Point(203, 184);
			this.lblMostrarResultado.Name = "lblMostrarResultado";
			this.lblMostrarResultado.Size = new System.Drawing.Size(0, 25);
			this.lblMostrarResultado.TabIndex = 4;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
			this.ClientSize = new System.Drawing.Size(341, 277);
			this.Controls.Add(this.lblMostrarResultado);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.btnClassificarNumero);
			this.Controls.Add(this.txtNumero);
			this.Controls.Add(this.lblNumero);
			this.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Classificação de Número";
			this.Enter += new System.EventHandler(this.MainFormEnter);
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
