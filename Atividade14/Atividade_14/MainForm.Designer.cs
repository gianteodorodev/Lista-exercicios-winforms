/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 24/06/2026
 * Time: 11:03
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Atividade_14
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lbltitulo;
		private System.Windows.Forms.Label lblDesejoCarro;
		private System.Windows.Forms.Label lblDinheiro;
		private System.Windows.Forms.Label lblResultado;
		private System.Windows.Forms.Label lblresultadofinal;
		private System.Windows.Forms.TextBox txtDesejoCarro;
		private System.Windows.Forms.TextBox txtDinheiro;
		private System.Windows.Forms.Button btnVerificarCompra;
		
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
			this.lblDesejoCarro = new System.Windows.Forms.Label();
			this.lblDinheiro = new System.Windows.Forms.Label();
			this.lblResultado = new System.Windows.Forms.Label();
			this.lblresultadofinal = new System.Windows.Forms.Label();
			this.txtDesejoCarro = new System.Windows.Forms.TextBox();
			this.txtDinheiro = new System.Windows.Forms.TextBox();
			this.btnVerificarCompra = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lbltitulo
			// 
			this.lbltitulo.AutoSize = true;
			this.lbltitulo.Font = new System.Drawing.Font("Arial", 18F);
			this.lbltitulo.Location = new System.Drawing.Point(211, 25);
			this.lbltitulo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lbltitulo.Name = "lbltitulo";
			this.lbltitulo.Size = new System.Drawing.Size(197, 27);
			this.lbltitulo.TabIndex = 0;
			this.lbltitulo.Text = "Compra de Carro";
			// 
			// lblDesejoCarro
			// 
			this.lblDesejoCarro.AutoSize = true;
			this.lblDesejoCarro.Location = new System.Drawing.Point(55, 140);
			this.lblDesejoCarro.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblDesejoCarro.Name = "lblDesejoCarro";
			this.lblDesejoCarro.Size = new System.Drawing.Size(304, 18);
			this.lblDesejoCarro.TabIndex = 1;
			this.lblDesejoCarro.Text = "Deseja comprar um carro novo? (sim/não):";
			// 
			// lblDinheiro
			// 
			this.lblDinheiro.AutoSize = true;
			this.lblDinheiro.Location = new System.Drawing.Point(86, 218);
			this.lblDinheiro.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblDinheiro.Name = "lblDinheiro";
			this.lblDinheiro.Size = new System.Drawing.Size(249, 18);
			this.lblDinheiro.TabIndex = 2;
			this.lblDinheiro.Text = "Tem dinheiro suficiente? (sim/não):";
			// 
			// lblResultado
			// 
			this.lblResultado.AutoSize = true;
			this.lblResultado.Location = new System.Drawing.Point(86, 392);
			this.lblResultado.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(82, 18);
			this.lblResultado.TabIndex = 3;
			this.lblResultado.Text = "Resultado:";
			// 
			// lblresultadofinal
			// 
			this.lblresultadofinal.AutoSize = true;
			this.lblresultadofinal.Location = new System.Drawing.Point(176, 392);
			this.lblresultadofinal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblresultadofinal.Name = "lblresultadofinal";
			this.lblresultadofinal.Size = new System.Drawing.Size(269, 18);
			this.lblresultadofinal.TabIndex = 4;
			this.lblresultadofinal.Text = "_____________________________";
			// 
			// txtDesejoCarro
			// 
			this.txtDesejoCarro.Location = new System.Drawing.Point(367, 137);
			this.txtDesejoCarro.Margin = new System.Windows.Forms.Padding(4);
			this.txtDesejoCarro.Name = "txtDesejoCarro";
			this.txtDesejoCarro.Size = new System.Drawing.Size(148, 26);
			this.txtDesejoCarro.TabIndex = 5;
			// 
			// txtDinheiro
			// 
			this.txtDinheiro.Font = new System.Drawing.Font("Arial", 12F);
			this.txtDinheiro.Location = new System.Drawing.Point(367, 211);
			this.txtDinheiro.Margin = new System.Windows.Forms.Padding(4);
			this.txtDinheiro.Name = "txtDinheiro";
			this.txtDinheiro.Size = new System.Drawing.Size(148, 26);
			this.txtDinheiro.TabIndex = 6;
			// 
			// btnVerificarCompra
			// 
			this.btnVerificarCompra.AutoSize = true;
			this.btnVerificarCompra.Font = new System.Drawing.Font("Arial", 16F);
			this.btnVerificarCompra.Location = new System.Drawing.Point(211, 279);
			this.btnVerificarCompra.Name = "btnVerificarCompra";
			this.btnVerificarCompra.Size = new System.Drawing.Size(197, 67);
			this.btnVerificarCompra.TabIndex = 7;
			this.btnVerificarCompra.Text = "VERIFICAR";
			this.btnVerificarCompra.UseVisualStyleBackColor = true;
			this.btnVerificarCompra.Click += new System.EventHandler(this.BtnVerificarCompraClick);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.ClientSize = new System.Drawing.Size(640, 453);
			this.Controls.Add(this.btnVerificarCompra);
			this.Controls.Add(this.txtDinheiro);
			this.Controls.Add(this.txtDesejoCarro);
			this.Controls.Add(this.lblresultadofinal);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.lblDinheiro);
			this.Controls.Add(this.lblDesejoCarro);
			this.Controls.Add(this.lbltitulo);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "MainForm";
			this.Text = "Atividade_14";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
