/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 23/06/2026
 * Time: 11:31
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Atividade11
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblValorA;
		private System.Windows.Forms.TextBox txtValorA;
		private System.Windows.Forms.Label lblValorB;
		private System.Windows.Forms.TextBox txtValorB;
		private System.Windows.Forms.Label lblValorC;
		private System.Windows.Forms.TextBox txtValorC;
		private System.Windows.Forms.Button btnCalcularEquacao;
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
			this.lblValorA = new System.Windows.Forms.Label();
			this.txtValorA = new System.Windows.Forms.TextBox();
			this.lblValorB = new System.Windows.Forms.Label();
			this.txtValorB = new System.Windows.Forms.TextBox();
			this.lblValorC = new System.Windows.Forms.Label();
			this.txtValorC = new System.Windows.Forms.TextBox();
			this.btnCalcularEquacao = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.lblMostrarResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// lblValorA
			// 
			this.lblValorA.AutoSize = true;
			this.lblValorA.Location = new System.Drawing.Point(12, 28);
			this.lblValorA.Name = "lblValorA";
			this.lblValorA.Size = new System.Drawing.Size(87, 23);
			this.lblValorA.TabIndex = 0;
			this.lblValorA.Text = "Valor de A:";
			// 
			// txtValorA
			// 
			this.txtValorA.Location = new System.Drawing.Point(105, 22);
			this.txtValorA.Name = "txtValorA";
			this.txtValorA.Size = new System.Drawing.Size(100, 29);
			this.txtValorA.TabIndex = 1;
			// 
			// lblValorB
			// 
			this.lblValorB.AutoSize = true;
			this.lblValorB.Location = new System.Drawing.Point(12, 69);
			this.lblValorB.Name = "lblValorB";
			this.lblValorB.Size = new System.Drawing.Size(87, 23);
			this.lblValorB.TabIndex = 2;
			this.lblValorB.Text = "Valor de B:";
			// 
			// txtValorB
			// 
			this.txtValorB.Location = new System.Drawing.Point(105, 63);
			this.txtValorB.Name = "txtValorB";
			this.txtValorB.Size = new System.Drawing.Size(100, 29);
			this.txtValorB.TabIndex = 3;
			// 
			// lblValorC
			// 
			this.lblValorC.AutoSize = true;
			this.lblValorC.Location = new System.Drawing.Point(12, 110);
			this.lblValorC.Name = "lblValorC";
			this.lblValorC.Size = new System.Drawing.Size(88, 23);
			this.lblValorC.TabIndex = 4;
			this.lblValorC.Text = "Valor de C:";
			// 
			// txtValorC
			// 
			this.txtValorC.Location = new System.Drawing.Point(105, 104);
			this.txtValorC.Name = "txtValorC";
			this.txtValorC.Size = new System.Drawing.Size(100, 29);
			this.txtValorC.TabIndex = 5;
			// 
			// btnCalcularEquacao
			// 
			this.btnCalcularEquacao.AutoSize = true;
			this.btnCalcularEquacao.Location = new System.Drawing.Point(45, 148);
			this.btnCalcularEquacao.Name = "btnCalcularEquacao";
			this.btnCalcularEquacao.Size = new System.Drawing.Size(132, 33);
			this.btnCalcularEquacao.TabIndex = 6;
			this.btnCalcularEquacao.Text = "Calcular Raízes";
			this.btnCalcularEquacao.UseVisualStyleBackColor = true;
			this.btnCalcularEquacao.Click += new System.EventHandler(this.BtnCalcularEquacaoClick);
			// 
			// lblResultado
			// 
			this.lblResultado.AutoSize = true;
			this.lblResultado.Location = new System.Drawing.Point(12, 193);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(86, 23);
			this.lblResultado.TabIndex = 7;
			this.lblResultado.Text = "Resultado:";
			// 
			// lblMostrarResultado
			// 
			this.lblMostrarResultado.AutoSize = true;
			this.lblMostrarResultado.Location = new System.Drawing.Point(104, 193);
			this.lblMostrarResultado.Name = "lblMostrarResultado";
			this.lblMostrarResultado.Size = new System.Drawing.Size(0, 23);
			this.lblMostrarResultado.TabIndex = 8;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.ClientSize = new System.Drawing.Size(341, 329);
			this.Controls.Add(this.lblMostrarResultado);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.btnCalcularEquacao);
			this.Controls.Add(this.txtValorC);
			this.Controls.Add(this.lblValorC);
			this.Controls.Add(this.txtValorB);
			this.Controls.Add(this.lblValorB);
			this.Controls.Add(this.txtValorA);
			this.Controls.Add(this.lblValorA);
			this.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Equação do segundo Grau";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
