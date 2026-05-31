namespace P1U6_252310425_POO2C
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                txtArchivo.Text = File.ReadAllText(openFileDialog1.FileName);
                ToolStripMenuItem item = new ToolStripMenuItem(openFileDialog1.FileName);

                item.Click += AbrirReciente;
                recientesToolStripMenuItem.DropDownItems.Add(item);

            }
        }

        private void AbrirReciente(object sender, EventArgs e)
        {
            ToolStripItem item = (ToolStripItem)sender;
            txtArchivo.Text = File.ReadAllText(item.Text);
        }

        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                StreamWriter escribir = new StreamWriter(saveFileDialog1.FileName);
                escribir.Write(txtArchivo.Text);
                escribir.Close();
                MessageBox.Show("Archivo guardado");
            }
        }

        private void guardarTodoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(saveFileDialog1.FileName, txtArchivo.Text);
                MessageBox.Show("Todo fue guardado correctamente");
            }
        }

        private void cbTamañoFuente_Click(object sender, EventArgs e)
        {

        }

        private void cbTipoFuente_Click(object sender, EventArgs e)
        {

        }

        private void recientesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void cbTamañoFuente_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cbTamañoFuente.Text != "")
            {
                float tamaño = float.Parse(cbTamañoFuente.Text);
                txtArchivo.Font = new Font(txtArchivo.Font.FontFamily, tamaño);
            }
        }

        private void cbTipoFuente_SelectedIndexChanged(object sender, EventArgs e)
        {
            float tamaño = txtArchivo.Font.Size;
            txtArchivo.Font = new Font(cbTipoFuente.Text, tamaño);
        }

        private bool oscuro = false;
        private void modoOscuroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (oscuro == false)
            {
                txtArchivo.BackColor = Color.Black;
                txtArchivo.ForeColor = Color.White;
                this.BackColor = Color.FromArgb(40, 40, 40);
                oscuro = true;
                modoOscuroToolStripMenuItem.Text ="Modo Claro";
            }
            else
            {
                txtArchivo.BackColor = Color.White;
                txtArchivo.ForeColor = Color.Black;
                this.BackColor = SystemColors.Control;
                oscuro = false;
                modoOscuroToolStripMenuItem.Text ="Modo Oscuro";
            }
        }
    }
}
