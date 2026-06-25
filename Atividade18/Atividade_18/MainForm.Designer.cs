/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 25/06/2026
 * Time: 09:01
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Atividade_18
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lbltitulo;
		private System.Windows.Forms.Label lblAcucar;
		private System.Windows.Forms.Label lblleite;
		private System.Windows.Forms.Label lblsaida;
		private System.Windows.Forms.Button btnpreparar;
		private System.Windows.Forms.TextBox txtacucar;
		private System.Windows.Forms.TextBox txtleite;
		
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
			this.lblAcucar = new System.Windows.Forms.Label();
			this.lblleite = new System.Windows.Forms.Label();
			this.lblsaida = new System.Windows.Forms.Label();
			this.btnpreparar = new System.Windows.Forms.Button();
			this.txtacucar = new System.Windows.Forms.TextBox();
			this.txtleite = new System.Windows.Forms.TextBox();
			this.SuspendLayout();
			// 
			// lbltitulo
			// 
			this.lbltitulo.AutoSize = true;
			this.lbltitulo.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lbltitulo.Location = new System.Drawing.Point(311, 37);
			this.lbltitulo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lbltitulo.Name = "lbltitulo";
			this.lbltitulo.Size = new System.Drawing.Size(108, 27);
			this.lbltitulo.TabIndex = 0;
			this.lbltitulo.Text = "Cafeteria";
			// 
			// lblAcucar
			// 
			this.lblAcucar.AutoSize = true;
			this.lblAcucar.Location = new System.Drawing.Point(54, 115);
			this.lblAcucar.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblAcucar.Name = "lblAcucar";
			this.lblAcucar.Size = new System.Drawing.Size(260, 18);
			this.lblAcucar.TabIndex = 1;
			this.lblAcucar.Text = "Deseja adicionar açúcar? (sim/não):";
			// 
			// lblleite
			// 
			this.lblleite.AutoSize = true;
			this.lblleite.Location = new System.Drawing.Point(54, 233);
			this.lblleite.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblleite.Name = "lblleite";
			this.lblleite.Size = new System.Drawing.Size(242, 18);
			this.lblleite.TabIndex = 2;
			this.lblleite.Text = "Deseja adicionar leite? (sim/não):";
			// 
			// lblsaida
			// 
			this.lblsaida.Location = new System.Drawing.Point(229, 447);
			this.lblsaida.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblsaida.Name = "lblsaida";
			this.lblsaida.Size = new System.Drawing.Size(230, 32);
			this.lblsaida.TabIndex = 3;
			this.lblsaida.Text = "__________________________";
			// 
			// btnpreparar
			// 
			this.btnpreparar.AutoSize = true;
			this.btnpreparar.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnpreparar.Location = new System.Drawing.Point(257, 308);
			this.btnpreparar.Margin = new System.Windows.Forms.Padding(4);
			this.btnpreparar.Name = "btnpreparar";
			this.btnpreparar.Size = new System.Drawing.Size(172, 90);
			this.btnpreparar.TabIndex = 4;
			this.btnpreparar.Text = "Preparar Café";
			this.btnpreparar.UseVisualStyleBackColor = true;
			this.btnpreparar.Click += new System.EventHandler(this.BtnprepararClick);
			// 
			// txtacucar
			// 
			this.txtacucar.Location = new System.Drawing.Point(311, 112);
			this.txtacucar.Margin = new System.Windows.Forms.Padding(4);
			this.txtacucar.Name = "txtacucar";
			this.txtacucar.Size = new System.Drawing.Size(148, 26);
			this.txtacucar.TabIndex = 5;
			// 
			// txtleite
			// 
			this.txtleite.Location = new System.Drawing.Point(311, 230);
			this.txtleite.Margin = new System.Windows.Forms.Padding(4);
			this.txtleite.Name = "txtleite";
			this.txtleite.Size = new System.Drawing.Size(148, 26);
			this.txtleite.TabIndex = 6;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.ClientSize = new System.Drawing.Size(684, 530);
			this.Controls.Add(this.txtleite);
			this.Controls.Add(this.txtacucar);
			this.Controls.Add(this.btnpreparar);
			this.Controls.Add(this.lblsaida);
			this.Controls.Add(this.lblleite);
			this.Controls.Add(this.lblAcucar);
			this.Controls.Add(this.lbltitulo);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4);
			this.Name = "MainForm";
			this.Text = "Atividade_18";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
