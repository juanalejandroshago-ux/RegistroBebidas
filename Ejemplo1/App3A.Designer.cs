namespace Ejemplo1
{
    partial class App3A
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
            menuStrip1 = new MenuStrip();
            cALCULADORAToolStripMenuItem = new ToolStripMenuItem();
            cAFETERIAToolStripMenuItem = new ToolStripMenuItem();
            aRCHIVOToolStripMenuItem = new ToolStripMenuItem();
            sALIRToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { cALCULADORAToolStripMenuItem, cAFETERIAToolStripMenuItem, aRCHIVOToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // cALCULADORAToolStripMenuItem
            // 
            cALCULADORAToolStripMenuItem.Name = "cALCULADORAToolStripMenuItem";
            cALCULADORAToolStripMenuItem.Size = new Size(125, 24);
            cALCULADORAToolStripMenuItem.Text = "CALCULADORA";
            cALCULADORAToolStripMenuItem.Click += cALCULADORAToolStripMenuItem_Click;
            // 
            // cAFETERIAToolStripMenuItem
            // 
            cAFETERIAToolStripMenuItem.Name = "cAFETERIAToolStripMenuItem";
            cAFETERIAToolStripMenuItem.Size = new Size(96, 24);
            cAFETERIAToolStripMenuItem.Text = "CAFETERIA";
            cAFETERIAToolStripMenuItem.Click += cAFETERIAToolStripMenuItem_Click;
            // 
            // aRCHIVOToolStripMenuItem
            // 
            aRCHIVOToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sALIRToolStripMenuItem });
            aRCHIVOToolStripMenuItem.Name = "aRCHIVOToolStripMenuItem";
            aRCHIVOToolStripMenuItem.Size = new Size(86, 24);
            aRCHIVOToolStripMenuItem.Text = "ARCHIVO";
            // 
            // sALIRToolStripMenuItem
            // 
            sALIRToolStripMenuItem.Name = "sALIRToolStripMenuItem";
            sALIRToolStripMenuItem.Size = new Size(130, 26);
            sALIRToolStripMenuItem.Text = "SALIR";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "Form2";
            Text = "App 3A";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem cALCULADORAToolStripMenuItem;
        private ToolStripMenuItem cAFETERIAToolStripMenuItem;
        private ToolStripMenuItem aRCHIVOToolStripMenuItem;
        private ToolStripMenuItem sALIRToolStripMenuItem;
    }
}