using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoRioMuqui
{
    public partial class AddLoteForm : Form
    {
        private TextBox txtNomeLote;
        private Button btnSave;
        public AddLoteForm()
        {
            InitializeComponent();
            this.Text = "Cadastrar Lote";
            this.Size = new System.Drawing.Size(300, 150);
            // Campo para nome do lote
            txtNomeLote = new TextBox { Location = new System.Drawing.Point(10, 30), Width = 260 };
            this.Controls.Add(new Label { Text = "Nome do Lote:", Location = new System.Drawing.Point(10, 10) });
            this.Controls.Add(txtNomeLote);
            // Botão salvar
            btnSave = new Button { Text = "Salvar", Location = new System.Drawing.Point(10, 60) };
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNomeLote.Text))
            {
                MessageBox.Show("Digite um nome para o lote.");
                return;
            }
            string query = "INSERT INTO Lotes (Nome) VALUES (@Nome)";
            DatabaseHelper.ExecuteNonQuery(query, new SQLiteParameter("@Nome", txtNomeLote.Text));
            MessageBox.Show("Lote cadastrado!");
            this.Close();
        }
    }
}
