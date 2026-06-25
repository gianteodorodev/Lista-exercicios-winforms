/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 25/06/2026
 * Time: 09:45
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Atividade_20
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lbltitulo;
		private System.Windows.Forms.Label lblcompra;
		private System.Windows.Forms.Label lblsaida;
		private System.Windows.Forms.TextBox txtcompra;
		private System.Windows.Forms.Button btnconfirmar;
		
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
			this.lblcompra = new System.Windows.Forms.Label();
			this.lblsaida = new System.Windows.Forms.Label();
			this.txtcompra = new System.Windows.Forms.TextBox();
			this.btnconfirmar = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lbltitulo
			// 
			this.lbltitulo.AutoSize = true;
			this.lbltitulo.Font = new System.Drawing.Font("Arial", 18F);
			this.lbltitulo.Location = new System.Drawing.Point(139, 19);
			this.lbltitulo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lbltitulo.Name = "lbltitulo";
			this.lbltitulo.Size = new System.Drawing.Size(183, 27);
			this.lbltitulo.TabIndex = 0;
			this.lbltitulo.Text = "Compra da Loja";
			// 
			// lblcompra
			// 
			this.lblcompra.AutoSize = true;
			this.lblcompra.Location = new System.Drawing.Point(3, 91);
			this.lblcompra.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblcompra.Name = "lblcompra";
			this.lblcompra.Size = new System.Drawing.Size(272, 18);
			this.lblcompra.TabIndex = 1;
			this.lblcompra.Text = "Deseja comprar o produto? (sim/não):";
			// 
			// lblsaida
			// 
			this.lblsaida.Location = new System.Drawing.Point(110, 293);
			this.lblsaida.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblsaida.Name = "lblsaida";
			this.lblsaida.Size = new System.Drawing.Size(196, 18);
			this.lblsaida.TabIndex = 2;
			this.lblsaida.Text = "__________________________________";
			// 
			// txtcompra
			// 
			this.txtcompra.Location = new System.Drawing.Point(283, 88);
			this.txtcompra.Margin = new System.Windows.Forms.Padding(4);
			this.txtcompra.Name = "txtcompra";
			this.txtcompra.Size = new System.Drawing.Size(121, 26);
			this.txtcompra.TabIndex = 3;
			// 
			// btnconfirmar
			// 
			this.btnconfirmar.Font = new System.Drawing.Font("Arial", 16F);
			this.btnconfirmar.Location = new System.Drawing.Point(110, 158);
			this.btnconfirmar.Margin = new System.Windows.Forms.Padding(4);
			this.btnconfirmar.Name = "btnconfirmar";
			this.btnconfirmar.Size = new System.Drawing.Size(196, 67);
			this.btnconfirmar.TabIndex = 4;
			this.btnconfirmar.Text = "Confirmar compra";
			this.btnconfirmar.UseVisualStyleBackColor = true;
			this.btnconfirmar.Click += new System.EventHandler(this.BtnconfirmarClick);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.ClientSize = new System.Drawing.Size(426, 361);
			this.Controls.Add(this.btnconfirmar);
			this.Controls.Add(this.txtcompra);
			this.Controls.Add(this.lblsaida);
			this.Controls.Add(this.lblcompra);
			this.Controls.Add(this.lbltitulo);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "MainForm";
			this.Text = "Atividade_20";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
