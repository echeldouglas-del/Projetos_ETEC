namespace Janela_MDI
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.Button Mensagem;
            System.Windows.Forms.Button Fechar;
            Mensagem = new System.Windows.Forms.Button();
            Fechar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Mensagem
            // 
            Mensagem.BackColor = System.Drawing.Color.White;
            Mensagem.Cursor = System.Windows.Forms.Cursors.Arrow;
            Mensagem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            Mensagem.Location = new System.Drawing.Point(306, 151);
            Mensagem.Name = "Mensagem";
            Mensagem.Size = new System.Drawing.Size(188, 33);
            Mensagem.TabIndex = 0;
            Mensagem.Text = "&Mensagem";
            Mensagem.UseVisualStyleBackColor = false;
            Mensagem.Click += new System.EventHandler(this.button1_Click);
            // 
            // Fechar
            // 
            Fechar.BackColor = System.Drawing.Color.White;
            Fechar.Cursor = System.Windows.Forms.Cursors.Arrow;
            Fechar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            Fechar.Location = new System.Drawing.Point(306, 240);
            Fechar.Name = "Fechar";
            Fechar.Size = new System.Drawing.Size(188, 33);
            Fechar.TabIndex = 1;
            Fechar.Text = "&Fechar";
            Fechar.UseVisualStyleBackColor = false;
            Fechar.Click += new System.EventHandler(this.Fechar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(Fechar);
            this.Controls.Add(Mensagem);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Janela Filha";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion
    }
}