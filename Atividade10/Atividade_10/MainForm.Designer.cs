/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 23/06/2026
 * Time: 11:46
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Atividade_10
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lbltitulo;
		private System.Windows.Forms.Label lblidade;
		private System.Windows.Forms.Label lblclassificação;
		private System.Windows.Forms.Label lblresultado;
		private System.Windows.Forms.TextBox txtidade;
		private System.Windows.Forms.Label lbltitulotabela;
		private System.Windows.Forms.ListBox lbllista;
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
			this.lblidade = new System.Windows.Forms.Label();
			this.lblclassificação = new System.Windows.Forms.Label();
			this.lblresultado = new System.Windows.Forms.Label();
			this.txtidade = new System.Windows.Forms.TextBox();
			this.lbltitulotabela = new System.Windows.Forms.Label();
			this.lbllista = new System.Windows.Forms.ListBox();
			this.btnverificar = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lbltitulo
			// 
			this.lbltitulo.AutoSize = true;
			this.lbltitulo.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lbltitulo.Location = new System.Drawing.Point(146, 9);
			this.lbltitulo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lbltitulo.Name = "lbltitulo";
			this.lbltitulo.Size = new System.Drawing.Size(284, 27);
			this.lbltitulo.TabIndex = 0;
			this.lbltitulo.Text = "Classificação dos Atletas ";
			// 
			// lblidade
			// 
			this.lblidade.AutoSize = true;
			this.lblidade.Location = new System.Drawing.Point(48, 248);
			this.lblidade.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblidade.Name = "lblidade";
			this.lblidade.Size = new System.Drawing.Size(174, 18);
			this.lblidade.TabIndex = 2;
			this.lblidade.Text = "Digite a idade do aluno:";
			// 
			// lblclassificação
			// 
			this.lblclassificação.AutoSize = true;
			this.lblclassificação.Location = new System.Drawing.Point(88, 330);
			this.lblclassificação.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblclassificação.Name = "lblclassificação";
			this.lblclassificação.Size = new System.Drawing.Size(107, 18);
			this.lblclassificação.TabIndex = 3;
			this.lblclassificação.Text = "Classificação:";
			// 
			// lblresultado
			// 
			this.lblresultado.AutoSize = true;
			this.lblresultado.Location = new System.Drawing.Point(230, 330);
			this.lblresultado.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblresultado.Name = "lblresultado";
			this.lblresultado.Size = new System.Drawing.Size(0, 18);
			this.lblresultado.TabIndex = 4;
			// 
			// txtidade
			// 
			this.txtidade.Location = new System.Drawing.Point(230, 245);
			this.txtidade.Margin = new System.Windows.Forms.Padding(4);
			this.txtidade.Name = "txtidade";
			this.txtidade.Size = new System.Drawing.Size(71, 26);
			this.txtidade.TabIndex = 5;
			// 
			// lbltitulotabela
			// 
			this.lbltitulotabela.AutoSize = true;
			this.lbltitulotabela.Font = new System.Drawing.Font("Arial", 16F);
			this.lbltitulotabela.Location = new System.Drawing.Point(230, 56);
			this.lbltitulotabela.Name = "lbltitulotabela";
			this.lbltitulotabela.Size = new System.Drawing.Size(72, 25);
			this.lbltitulotabela.TabIndex = 6;
			this.lbltitulotabela.Text = "LISTA";
			// 
			// lbllista
			// 
			this.lbllista.BackColor = System.Drawing.SystemColors.Menu;
			this.lbllista.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.lbllista.FormattingEnabled = true;
			this.lbllista.ItemHeight = 18;
			this.lbllista.Items.AddRange(new object[] {
			"Infantil A            5  a  7 anos",
			"Infantil B            8  a 10 anos",
			"Juvenil A           11 a 13 anos",
			"Juvenil B           14 a 17 anos",
			"Sênior                maiore 18 anos"});
			this.lbllista.Location = new System.Drawing.Point(147, 97);
			this.lbllista.Name = "lbllista";
			this.lbllista.Size = new System.Drawing.Size(283, 90);
			this.lbllista.TabIndex = 8;
			// 
			// btnverificar
			// 
			this.btnverificar.AutoSize = true;
			this.btnverificar.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnverificar.Location = new System.Drawing.Point(378, 205);
			this.btnverificar.Name = "btnverificar";
			this.btnverificar.Size = new System.Drawing.Size(107, 101);
			this.btnverificar.TabIndex = 9;
			this.btnverificar.Text = "Verificar";
			this.btnverificar.UseVisualStyleBackColor = true;
			this.btnverificar.Click += new System.EventHandler(this.BtnverificarClick);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(548, 508);
			this.Controls.Add(this.btnverificar);
			this.Controls.Add(this.lbllista);
			this.Controls.Add(this.lbltitulotabela);
			this.Controls.Add(this.txtidade);
			this.Controls.Add(this.lblresultado);
			this.Controls.Add(this.lblclassificação);
			this.Controls.Add(this.lblidade);
			this.Controls.Add(this.lbltitulo);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "MainForm";
			this.Text = "Atividade_10";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
