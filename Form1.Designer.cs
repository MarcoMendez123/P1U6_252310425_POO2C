namespace P1U6_252310425_POO2C
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            abrirToolStripMenuItem = new ToolStripMenuItem();
            guardarToolStripMenuItem = new ToolStripMenuItem();
            guardarTodoToolStripMenuItem = new ToolStripMenuItem();
            recientesToolStripMenuItem = new ToolStripMenuItem();
            formatoToolStripMenuItem = new ToolStripMenuItem();
            cbTamañoFuente = new ToolStripComboBox();
            cbTipoFuente = new ToolStripComboBox();
            personalizarToolStripMenuItem = new ToolStripMenuItem();
            modoOscuroToolStripMenuItem = new ToolStripMenuItem();
            txtArchivo = new TextBox();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { archivoToolStripMenuItem, formatoToolStripMenuItem, personalizarToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(346, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { abrirToolStripMenuItem, guardarToolStripMenuItem, guardarTodoToolStripMenuItem, recientesToolStripMenuItem });
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(60, 20);
            archivoToolStripMenuItem.Text = "Archivo";
            // 
            // abrirToolStripMenuItem
            // 
            abrirToolStripMenuItem.Name = "abrirToolStripMenuItem";
            abrirToolStripMenuItem.Size = new Size(153, 22);
            abrirToolStripMenuItem.Text = "Abrir";
            abrirToolStripMenuItem.Click += abrirToolStripMenuItem_Click;
            // 
            // guardarToolStripMenuItem
            // 
            guardarToolStripMenuItem.Name = "guardarToolStripMenuItem";
            guardarToolStripMenuItem.Size = new Size(153, 22);
            guardarToolStripMenuItem.Text = "Guardar";
            guardarToolStripMenuItem.Click += guardarToolStripMenuItem_Click;
            // 
            // guardarTodoToolStripMenuItem
            // 
            guardarTodoToolStripMenuItem.Name = "guardarTodoToolStripMenuItem";
            guardarTodoToolStripMenuItem.Size = new Size(153, 22);
            guardarTodoToolStripMenuItem.Text = "Guardar todo...";
            guardarTodoToolStripMenuItem.Click += guardarTodoToolStripMenuItem_Click;
            // 
            // recientesToolStripMenuItem
            // 
            recientesToolStripMenuItem.Name = "recientesToolStripMenuItem";
            recientesToolStripMenuItem.Size = new Size(153, 22);
            recientesToolStripMenuItem.Text = "Recientes";
            recientesToolStripMenuItem.Click += recientesToolStripMenuItem_Click;
            // 
            // formatoToolStripMenuItem
            // 
            formatoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { cbTamañoFuente, cbTipoFuente });
            formatoToolStripMenuItem.Name = "formatoToolStripMenuItem";
            formatoToolStripMenuItem.Size = new Size(64, 20);
            formatoToolStripMenuItem.Text = "Formato";
            // 
            // cbTamañoFuente
            // 
            cbTamañoFuente.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTamañoFuente.Items.AddRange(new object[] { "8", "10", "12", "14", "16", "18", "20", "24", "28", "32" });
            cbTamañoFuente.Name = "cbTamañoFuente";
            cbTamañoFuente.Size = new Size(121, 23);
            cbTamañoFuente.SelectedIndexChanged += cbTamañoFuente_SelectedIndexChanged_1;
            cbTamañoFuente.Click += cbTamañoFuente_Click;
            // 
            // cbTipoFuente
            // 
            cbTipoFuente.Items.AddRange(new object[] { "Arial", "Calibri", "Consolas", "Tahoma", "Verdana", "Times New Roman" });
            cbTipoFuente.Name = "cbTipoFuente";
            cbTipoFuente.Size = new Size(121, 23);
            cbTipoFuente.SelectedIndexChanged += cbTipoFuente_SelectedIndexChanged;
            cbTipoFuente.Click += cbTipoFuente_Click;
            // 
            // personalizarToolStripMenuItem
            // 
            personalizarToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { modoOscuroToolStripMenuItem });
            personalizarToolStripMenuItem.Name = "personalizarToolStripMenuItem";
            personalizarToolStripMenuItem.Size = new Size(82, 20);
            personalizarToolStripMenuItem.Text = "Personalizar";
            // 
            // modoOscuroToolStripMenuItem
            // 
            modoOscuroToolStripMenuItem.Name = "modoOscuroToolStripMenuItem";
            modoOscuroToolStripMenuItem.Size = new Size(147, 22);
            modoOscuroToolStripMenuItem.Text = "Modo Oscuro";
            modoOscuroToolStripMenuItem.Click += modoOscuroToolStripMenuItem_Click;
            // 
            // txtArchivo
            // 
            txtArchivo.Location = new Point(12, 27);
            txtArchivo.Multiline = true;
            txtArchivo.Name = "txtArchivo";
            txtArchivo.Size = new Size(255, 124);
            txtArchivo.TabIndex = 1;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(346, 186);
            Controls.Add(txtArchivo);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem abrirToolStripMenuItem;
        private ToolStripMenuItem guardarToolStripMenuItem;
        private ToolStripMenuItem guardarTodoToolStripMenuItem;
        private ToolStripMenuItem formatoToolStripMenuItem;
        private ToolStripComboBox cbTamañoFuente;
        private ToolStripComboBox cbTipoFuente;
        private TextBox txtArchivo;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
        private ToolStripMenuItem recientesToolStripMenuItem;
        private ToolStripMenuItem personalizarToolStripMenuItem;
        private ToolStripMenuItem modoOscuroToolStripMenuItem;
    }
}
