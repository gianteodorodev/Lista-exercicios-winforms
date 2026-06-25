/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 11/06/2026
 * Time: 08:38
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace TelaLogin
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblTitulo;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox txtUsuario;
		private System.Windows.Forms.TextBox txtSenha;
		private System.Windows.Forms.PictureBox pictureBoxSenha;
		private System.Windows.Forms.Button btnEntrar;
		private System.Windows.Forms.LinkLabel lblCadastrar;
		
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			this.lblTitulo = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.txtUsuario = new System.Windows.Forms.TextBox();
			this.txtSenha = new System.Windows.Forms.TextBox();
			this.pictureBoxSenha = new System.Windows.Forms.PictureBox();
			this.btnEntrar = new System.Windows.Forms.Button();
			this.lblCadastrar = new System.Windows.Forms.LinkLabel();
			((System.ComponentModel.ISupportInitialize)(this.pictureBoxSenha)).BeginInit();
			this.SuspendLayout();
			// 
			// lblTitulo
			// 
			this.lblTitulo.AutoSize = true;
			this.lblTitulo.Font = new System.Drawing.Font("Arial Narrow", 20.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitulo.Location = new System.Drawing.Point(297, 26);
			this.lblTitulo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblTitulo.Name = "lblTitulo";
			this.lblTitulo.Size = new System.Drawing.Size(67, 31);
			this.lblTitulo.TabIndex = 0;
			this.lblTitulo.Text = "Login";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(33, 106);
			this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(57, 20);
			this.label1.TabIndex = 1;
			this.label1.Text = "Usuário:";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(33, 175);
			this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(49, 20);
			this.label2.TabIndex = 2;
			this.label2.Text = "Senha:";
			// 
			// txtUsuario
			// 
			this.txtUsuario.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtUsuario.Location = new System.Drawing.Point(117, 106);
			this.txtUsuario.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtUsuario.Name = "txtUsuario";
			this.txtUsuario.Size = new System.Drawing.Size(411, 26);
			this.txtUsuario.TabIndex = 3;
			this.txtUsuario.TextChanged += new System.EventHandler(this.TxtUsuarioTextChanged);
			// 
			// txtSenha
			// 
			this.txtSenha.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtSenha.Location = new System.Drawing.Point(117, 175);
			this.txtSenha.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.txtSenha.Name = "txtSenha";
			this.txtSenha.PasswordChar = '#';
			this.txtSenha.Size = new System.Drawing.Size(411, 26);
			this.txtSenha.TabIndex = 4;
			// 
			// pictureBoxSenha
			// 
			this.pictureBoxSenha.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxSenha.Image")));
			this.pictureBoxSenha.Location = new System.Drawing.Point(536, 178);
			this.pictureBoxSenha.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.pictureBoxSenha.Name = "pictureBoxSenha";
			this.pictureBoxSenha.Size = new System.Drawing.Size(32, 23);
			this.pictureBoxSenha.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBoxSenha.TabIndex = 5;
			this.pictureBoxSenha.TabStop = false;
			this.pictureBoxSenha.Click += new System.EventHandler(this.PictureBoxSenhaClick);
			// 
			// btnEntrar
			// 
			this.btnEntrar.AutoSize = true;
			this.btnEntrar.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnEntrar.Location = new System.Drawing.Point(297, 230);
			this.btnEntrar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btnEntrar.Name = "btnEntrar";
			this.btnEntrar.Size = new System.Drawing.Size(67, 46);
			this.btnEntrar.TabIndex = 6;
			this.btnEntrar.Text = "Entrar";
			this.btnEntrar.UseVisualStyleBackColor = true;
			this.btnEntrar.Click += new System.EventHandler(this.BtnEntrarClick);
			// 
			// lblCadastrar
			// 
			this.lblCadastrar.ActiveLinkColor = System.Drawing.Color.Blue;
			this.lblCadastrar.AutoSize = true;
			this.lblCadastrar.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblCadastrar.Location = new System.Drawing.Point(290, 323);
			this.lblCadastrar.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblCadastrar.Name = "lblCadastrar";
			this.lblCadastrar.Size = new System.Drawing.Size(74, 20);
			this.lblCadastrar.TabIndex = 7;
			this.lblCadastrar.TabStop = true;
			this.lblCadastrar.Text = "Criar Conta";
			this.lblCadastrar.VisitedLinkColor = System.Drawing.Color.Blue;
			this.lblCadastrar.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LblCadastrarLinkClicked);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(633, 392);
			this.Controls.Add(this.lblCadastrar);
			this.Controls.Add(this.btnEntrar);
			this.Controls.Add(this.pictureBoxSenha);
			this.Controls.Add(this.txtSenha);
			this.Controls.Add(this.txtUsuario);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.lblTitulo);
			this.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Sistema de Login";
			this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainFormFormClosed);
			this.Load += new System.EventHandler(this.MainFormLoad);
			((System.ComponentModel.ISupportInitialize)(this.pictureBoxSenha)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
