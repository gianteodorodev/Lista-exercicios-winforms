/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 25/06/2026
 * Time: 10:45
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Atividade25
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblCancelar;
		private System.Windows.Forms.TextBox txtCancelar;
		private System.Windows.Forms.Button btnVerificarCancelamento;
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
			this.lblCancelar = new System.Windows.Forms.Label();
			this.txtCancelar = new System.Windows.Forms.TextBox();
			this.btnVerificarCancelamento = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.lblMostrarResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lblCancelar
			// 
			this.lblCancelar.AutoSize = true;
			this.lblCancelar.Location = new System.Drawing.Point(12, 26);
			this.lblCancelar.Name = "lblCancelar";
			this.lblCancelar.Size = new System.Drawing.Size(359, 23);
			this.lblCancelar.TabIndex = 0;
			this.lblCancelar.Text = "Você não deseja cancelar a operação? (sim/não):";
			// 
			// txtCancelar
			// 
			this.txtCancelar.Location = new System.Drawing.Point(377, 20);
			this.txtCancelar.Name = "txtCancelar";
			this.txtCancelar.Size = new System.Drawing.Size(100, 29);
			this.txtCancelar.TabIndex = 1;
			// 
			// btnVerificarCancelamento
			// 
			this.btnVerificarCancelamento.AutoSize = true;
			this.btnVerificarCancelamento.Location = new System.Drawing.Point(176, 79);
			this.btnVerificarCancelamento.Name = "btnVerificarCancelamento";
			this.btnVerificarCancelamento.Size = new System.Drawing.Size(175, 33);
			this.btnVerificarCancelamento.TabIndex = 2;
			this.btnVerificarCancelamento.Text = "Verifica cancelamento";
			this.btnVerificarCancelamento.UseVisualStyleBackColor = true;
			this.btnVerificarCancelamento.Click += new System.EventHandler(this.BtnVerificarCancelamentoClick);
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(12, 132);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(100, 23);
			this.lblResultado.TabIndex = 3;
			this.lblResultado.Text = "Resultado:";
			// 
			// lblMostrarResultado
			// 
			this.lblMostrarResultado.AutoSize = true;
			this.lblMostrarResultado.Location = new System.Drawing.Point(118, 132);
			this.lblMostrarResultado.Name = "lblMostrarResultado";
			this.lblMostrarResultado.Size = new System.Drawing.Size(0, 23);
			this.lblMostrarResultado.TabIndex = 4;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.ClientSize = new System.Drawing.Size(588, 390);
			this.Controls.Add(this.lblMostrarResultado);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.btnVerificarCancelamento);
			this.Controls.Add(this.txtCancelar);
			this.Controls.Add(this.lblCancelar);
			this.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Confirmação de cancelamento";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
