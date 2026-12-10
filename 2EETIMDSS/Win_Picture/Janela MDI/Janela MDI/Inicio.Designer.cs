namespace Janela_MDI
{
    partial class Inicio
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Inicio));
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.Criar = new System.Windows.Forms.ToolStripDropDownButton();
            this.formulárioFIlhoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.formulárioFilho2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sairToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Formato = new System.Windows.Forms.ToolStripDropDownButton();
            this.cascataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.horizontalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.verticalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Criar,
            this.Formato});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(800, 25);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // Criar
            // 
            this.Criar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.Criar.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.formulárioFIlhoToolStripMenuItem,
            this.formulárioFilho2ToolStripMenuItem,
            this.sairToolStripMenuItem});
            this.Criar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Criar.Name = "Criar";
            this.Criar.Size = new System.Drawing.Size(45, 22);
            this.Criar.Text = "Criar";
            // 
            // formulárioFIlhoToolStripMenuItem
            // 
            this.formulárioFIlhoToolStripMenuItem.Name = "formulárioFIlhoToolStripMenuItem";
            this.formulárioFIlhoToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.formulárioFIlhoToolStripMenuItem.Text = "Formulário FIlho";
            this.formulárioFIlhoToolStripMenuItem.Click += new System.EventHandler(this.formulárioFIlhoToolStripMenuItem_Click);
            // 
            // formulárioFilho2ToolStripMenuItem
            // 
            this.formulárioFilho2ToolStripMenuItem.Name = "formulárioFilho2ToolStripMenuItem";
            this.formulárioFilho2ToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.formulárioFilho2ToolStripMenuItem.Text = "Formulário Filho 2";
            this.formulárioFilho2ToolStripMenuItem.Click += new System.EventHandler(this.formulárioFilho2ToolStripMenuItem_Click);
            // 
            // sairToolStripMenuItem
            // 
            this.sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            this.sairToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.sairToolStripMenuItem.Text = "Sair";
            this.sairToolStripMenuItem.Click += new System.EventHandler(this.sairToolStripMenuItem_Click);
            // 
            // Formato
            // 
            this.Formato.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.Formato.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cascataToolStripMenuItem,
            this.horizontalToolStripMenuItem,
            this.verticalToolStripMenuItem});
            this.Formato.Image = ((System.Drawing.Image)(resources.GetObject("Formato.Image")));
            this.Formato.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Formato.Name = "Formato";
            this.Formato.Size = new System.Drawing.Size(156, 22);
            this.Formato.Text = "Formato de Apresentação";
            // 
            // cascataToolStripMenuItem
            // 
            this.cascataToolStripMenuItem.Name = "cascataToolStripMenuItem";
            this.cascataToolStripMenuItem.Size = new System.Drawing.Size(129, 22);
            this.cascataToolStripMenuItem.Text = "Cascata";
            this.cascataToolStripMenuItem.Click += new System.EventHandler(this.cascataToolStripMenuItem_Click);
            // 
            // horizontalToolStripMenuItem
            // 
            this.horizontalToolStripMenuItem.Name = "horizontalToolStripMenuItem";
            this.horizontalToolStripMenuItem.Size = new System.Drawing.Size(129, 22);
            this.horizontalToolStripMenuItem.Text = "Horizontal";
            this.horizontalToolStripMenuItem.Click += new System.EventHandler(this.horizontalToolStripMenuItem_Click);
            // 
            // verticalToolStripMenuItem
            // 
            this.verticalToolStripMenuItem.Name = "verticalToolStripMenuItem";
            this.verticalToolStripMenuItem.Size = new System.Drawing.Size(129, 22);
            this.verticalToolStripMenuItem.Text = "Vertical";
            this.verticalToolStripMenuItem.Click += new System.EventHandler(this.verticalToolStripMenuItem_Click);
            // 
            // Inicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.toolStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.IsMdiContainer = true;
            this.MaximizeBox = false;
            this.Name = "Inicio";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripDropDownButton Criar;
        private System.Windows.Forms.ToolStripMenuItem formulárioFIlhoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem formulárioFilho2ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sairToolStripMenuItem;
        private System.Windows.Forms.ToolStripDropDownButton Formato;
        private System.Windows.Forms.ToolStripMenuItem cascataToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem horizontalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem verticalToolStripMenuItem;
    }
}

