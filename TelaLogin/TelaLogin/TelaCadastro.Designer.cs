/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 11/06/2026
 * Time: 11:41
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace TelaLogin
{
	partial class TelaCadastro
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtNovoUsuario;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox txtNovaSenha;
		private System.Windows.Forms.PictureBox pictureBox1;
		private System.Windows.Forms.Button btnCriar;
		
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TelaCadastro));
			this.label1 = new System.Windows.Forms.Label();
			this.txtNovoUsuario = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.txtNovaSenha = new System.Windows.Forms.TextBox();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.btnCriar = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(13, 39);
			this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(88, 20);
			this.label1.TabIndex = 0;
			this.label1.Text = "Criar Usuário:";
			// 
			// txtNovoUsuario
			// 
			this.txtNovoUsuario.Location = new System.Drawing.Point(97, 33);
			this.txtNovoUsuario.Name = "txtNovoUsuario";
			this.txtNovoUsuario.Size = new System.Drawing.Size(227, 26);
			this.txtNovoUsuario.TabIndex = 1;
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(12, 88);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(100, 23);
			this.label2.TabIndex = 2;
			this.label2.Text = "Nova Senha:";
			// 
			// txtNovaSenha
			// 
			this.txtNovaSenha.Location = new System.Drawing.Point(97, 85);
			this.txtNovaSenha.Name = "txtNovaSenha";
			this.txtNovaSenha.PasswordChar = '#';
			this.txtNovaSenha.Size = new System.Drawing.Size(227, 26);
			this.txtNovaSenha.TabIndex = 3;
			// 
			// pictureBox1
			// 
			this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
			this.pictureBox1.Location = new System.Drawing.Point(330, 97);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(16, 14);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 4;
			this.pictureBox1.TabStop = false;
			// 
			// btnCriar
			// 
			this.btnCriar.AutoSize = true;
			this.btnCriar.Location = new System.Drawing.Point(166, 141);
			this.btnCriar.Name = "btnCriar";
			this.btnCriar.Size = new System.Drawing.Size(84, 39);
			this.btnCriar.TabIndex = 5;
			this.btnCriar.Text = "Criar Conta";
			this.btnCriar.UseVisualStyleBackColor = true;
			this.btnCriar.Click += new System.EventHandler(this.BtnCriarClick);
			// 
			// TelaCadastro
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(491, 431);
			this.Controls.Add(this.btnCriar);
			this.Controls.Add(this.pictureBox1);
			this.Controls.Add(this.txtNovaSenha);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.txtNovoUsuario);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.Name = "TelaCadastro";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "TelaCadastro";
			this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.TelaCadastroFormClosed);
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
