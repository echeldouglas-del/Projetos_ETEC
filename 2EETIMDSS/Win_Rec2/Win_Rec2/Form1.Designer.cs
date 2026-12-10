namespace Win_Rec2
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
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.adiciona = new System.Windows.Forms.Button();
            this.elimina = new System.Windows.Forms.Button();
            this.limpatd = new System.Windows.Forms.Button();
            this.limpa = new System.Windows.Forms.Button();
            this.sair = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.creditos = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(24, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Digite um Texto:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(156, 30);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(511, 20);
            this.textBox1.TabIndex = 1;
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(27, 75);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(651, 186);
            this.listBox1.TabIndex = 3;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // adiciona
            // 
            this.adiciona.BackColor = System.Drawing.Color.YellowGreen;
            this.adiciona.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.adiciona.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.adiciona.Location = new System.Drawing.Point(713, 235);
            this.adiciona.Name = "adiciona";
            this.adiciona.Size = new System.Drawing.Size(75, 35);
            this.adiciona.TabIndex = 4;
            this.adiciona.Text = "&Adicionar";
            this.adiciona.UseVisualStyleBackColor = false;
            this.adiciona.Click += new System.EventHandler(this.adiciona_Click);
            // 
            // elimina
            // 
            this.elimina.BackColor = System.Drawing.Color.Red;
            this.elimina.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.elimina.Location = new System.Drawing.Point(713, 276);
            this.elimina.Name = "elimina";
            this.elimina.Size = new System.Drawing.Size(75, 35);
            this.elimina.TabIndex = 5;
            this.elimina.Text = "&Eliminar";
            this.elimina.UseVisualStyleBackColor = false;
            this.elimina.Click += new System.EventHandler(this.elimina_Click);
            // 
            // limpatd
            // 
            this.limpatd.BackColor = System.Drawing.Color.LightSalmon;
            this.limpatd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.limpatd.Location = new System.Drawing.Point(713, 317);
            this.limpatd.Name = "limpatd";
            this.limpatd.Size = new System.Drawing.Size(75, 57);
            this.limpatd.TabIndex = 6;
            this.limpatd.Text = "Limpar todos os itens";
            this.limpatd.UseVisualStyleBackColor = false;
            this.limpatd.Click += new System.EventHandler(this.limpatd_Click);
            // 
            // limpa
            // 
            this.limpa.BackColor = System.Drawing.Color.LightYellow;
            this.limpa.Location = new System.Drawing.Point(713, 377);
            this.limpa.Name = "limpa";
            this.limpa.Size = new System.Drawing.Size(75, 35);
            this.limpa.TabIndex = 7;
            this.limpa.Text = "&Limpar";
            this.limpa.UseVisualStyleBackColor = false;
            this.limpa.Click += new System.EventHandler(this.limpa_Click);
            // 
            // sair
            // 
            this.sair.BackColor = System.Drawing.Color.Tomato;
            this.sair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sair.Location = new System.Drawing.Point(713, 418);
            this.sair.Name = "sair";
            this.sair.Size = new System.Drawing.Size(75, 35);
            this.sair.TabIndex = 8;
            this.sair.Text = "&Sair";
            this.sair.UseVisualStyleBackColor = false;
            this.sair.Click += new System.EventHandler(this.sair_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(38, 295);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(120, 16);
            this.label2.TabIndex = 9;
            this.label2.Text = "Posição na Lista:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(24, 336);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(134, 16);
            this.label3.TabIndex = 10;
            this.label3.Text = "Texto Selecionado:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(52, 377);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(106, 16);
            this.label4.TabIndex = 11;
            this.label4.Text = "Total de Itens:";
            // 
            // textBox2
            // 
            this.textBox2.Enabled = false;
            this.textBox2.Location = new System.Drawing.Point(164, 294);
            this.textBox2.Multiline = true;
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(105, 24);
            this.textBox2.TabIndex = 12;
            // 
            // textBox3
            // 
            this.textBox3.Enabled = false;
            this.textBox3.Location = new System.Drawing.Point(164, 335);
            this.textBox3.Multiline = true;
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(265, 24);
            this.textBox3.TabIndex = 13;
            // 
            // textBox4
            // 
            this.textBox4.Enabled = false;
            this.textBox4.Location = new System.Drawing.Point(164, 376);
            this.textBox4.Multiline = true;
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(125, 24);
            this.textBox4.TabIndex = 14;
            // 
            // creditos
            // 
            this.creditos.BackColor = System.Drawing.Color.Gray;
            this.creditos.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.creditos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.creditos.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.creditos.ForeColor = System.Drawing.SystemColors.ControlText;
            this.creditos.Location = new System.Drawing.Point(27, 418);
            this.creditos.Name = "creditos";
            this.creditos.Size = new System.Drawing.Size(127, 32);
            this.creditos.TabIndex = 16;
            this.creditos.Text = "&Créditos";
            this.creditos.UseVisualStyleBackColor = false;
            this.creditos.Click += new System.EventHandler(this.creditos_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(800, 473);
            this.Controls.Add(this.creditos);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.sair);
            this.Controls.Add(this.limpa);
            this.Controls.Add(this.limpatd);
            this.Controls.Add(this.elimina);
            this.Controls.Add(this.adiciona);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ListBox";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button adiciona;
        private System.Windows.Forms.Button elimina;
        private System.Windows.Forms.Button limpatd;
        private System.Windows.Forms.Button limpa;
        private System.Windows.Forms.Button sair;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Button creditos;
    }
}

