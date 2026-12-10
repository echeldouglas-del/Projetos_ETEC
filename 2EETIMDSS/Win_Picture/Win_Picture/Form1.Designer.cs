namespace Win_Picture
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.Borda3 = new System.Windows.Forms.RadioButton();
            this.Borda2 = new System.Windows.Forms.RadioButton();
            this.Borda1 = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.SemIMG = new System.Windows.Forms.RadioButton();
            this.Imagem2 = new System.Windows.Forms.RadioButton();
            this.imagem1 = new System.Windows.Forms.RadioButton();
            this.pcb = new System.Windows.Forms.PictureBox();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcb)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.checkBox1);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.pcb);
            this.groupBox1.Location = new System.Drawing.Point(13, 13);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(596, 469);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Gainsboro;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(435, 385);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(151, 70);
            this.button1.TabIndex = 4;
            this.button1.Text = "&SAIR";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox1.Location = new System.Drawing.Point(432, 348);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(154, 19);
            this.checkBox1.TabIndex = 3;
            this.checkBox1.Text = "Imagem Visível/Invisível";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.Borda3);
            this.groupBox3.Controls.Add(this.Borda2);
            this.groupBox3.Controls.Add(this.Borda1);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(219, 339);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(206, 116);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Borda";
            // 
            // Borda3
            // 
            this.Borda3.AutoSize = true;
            this.Borda3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Borda3.Location = new System.Drawing.Point(15, 81);
            this.Borda3.Name = "Borda3";
            this.Borda3.Size = new System.Drawing.Size(42, 20);
            this.Borda3.TabIndex = 5;
            this.Borda3.TabStop = true;
            this.Borda3.Text = "3D";
            this.Borda3.UseVisualStyleBackColor = true;
            this.Borda3.CheckedChanged += new System.EventHandler(this.Borda3_CheckedChanged);
            // 
            // Borda2
            // 
            this.Borda2.AutoSize = true;
            this.Borda2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Borda2.Location = new System.Drawing.Point(15, 55);
            this.Borda2.Name = "Borda2";
            this.Borda2.Size = new System.Drawing.Size(102, 20);
            this.Borda2.TabIndex = 4;
            this.Borda2.TabStop = true;
            this.Borda2.Text = "Fixa Simples";
            this.Borda2.UseVisualStyleBackColor = true;
            this.Borda2.CheckedChanged += new System.EventHandler(this.Borda2_CheckedChanged);
            // 
            // Borda1
            // 
            this.Borda1.AutoSize = true;
            this.Borda1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Borda1.Location = new System.Drawing.Point(15, 29);
            this.Borda1.Name = "Borda1";
            this.Borda1.Size = new System.Drawing.Size(93, 20);
            this.Borda1.TabIndex = 3;
            this.Borda1.TabStop = true;
            this.Borda1.Text = "Sem Borda";
            this.Borda1.UseVisualStyleBackColor = true;
            this.Borda1.CheckedChanged += new System.EventHandler(this.Borda1_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.SemIMG);
            this.groupBox2.Controls.Add(this.Imagem2);
            this.groupBox2.Controls.Add(this.imagem1);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(7, 339);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(206, 116);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Imagens";
            // 
            // SemIMG
            // 
            this.SemIMG.AutoSize = true;
            this.SemIMG.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SemIMG.Location = new System.Drawing.Point(16, 81);
            this.SemIMG.Name = "SemIMG";
            this.SemIMG.Size = new System.Drawing.Size(105, 20);
            this.SemIMG.TabIndex = 2;
            this.SemIMG.TabStop = true;
            this.SemIMG.Text = "Sem Imagem";
            this.SemIMG.UseVisualStyleBackColor = true;
            this.SemIMG.CheckedChanged += new System.EventHandler(this.SemIMG_CheckedChanged);
            // 
            // Imagem2
            // 
            this.Imagem2.AutoSize = true;
            this.Imagem2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Imagem2.Location = new System.Drawing.Point(16, 55);
            this.Imagem2.Name = "Imagem2";
            this.Imagem2.Size = new System.Drawing.Size(84, 20);
            this.Imagem2.TabIndex = 1;
            this.Imagem2.TabStop = true;
            this.Imagem2.Text = "Imagem 2";
            this.Imagem2.UseVisualStyleBackColor = true;
            this.Imagem2.CheckedChanged += new System.EventHandler(this.Imagem2_CheckedChanged);
            // 
            // imagem1
            // 
            this.imagem1.AutoSize = true;
            this.imagem1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.imagem1.Location = new System.Drawing.Point(16, 29);
            this.imagem1.Name = "imagem1";
            this.imagem1.Size = new System.Drawing.Size(84, 20);
            this.imagem1.TabIndex = 0;
            this.imagem1.TabStop = true;
            this.imagem1.Text = "Imagem 1";
            this.imagem1.UseVisualStyleBackColor = true;
            this.imagem1.CheckedChanged += new System.EventHandler(this.imagem1_CheckedChanged);
            // 
            // pcb
            // 
            this.pcb.ErrorImage = null;
            this.pcb.InitialImage = null;
            this.pcb.Location = new System.Drawing.Point(7, 20);
            this.pcb.Name = "pcb";
            this.pcb.Size = new System.Drawing.Size(582, 297);
            this.pcb.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pcb.TabIndex = 0;
            this.pcb.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(621, 485);
            this.Controls.Add(this.groupBox1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pictures, Radiobutton, Checkbox";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcb)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.PictureBox pcb;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.RadioButton imagem1;
        private System.Windows.Forms.RadioButton Borda3;
        private System.Windows.Forms.RadioButton Borda2;
        private System.Windows.Forms.RadioButton Borda1;
        private System.Windows.Forms.RadioButton SemIMG;
        private System.Windows.Forms.RadioButton Imagem2;
    }
}

