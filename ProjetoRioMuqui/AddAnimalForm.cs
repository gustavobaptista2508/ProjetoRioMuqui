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
    public partial class AddAnimalForm : Form
    {
        public AddAnimalForm()
        {
            InitializeComponent();
            LoadLotes();
            this.Text = "Adicionar Animal";
        }

        private void LoadLotes()
        {
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT ID, Nome FROM Lotes");
            cmbLotes.DataSource = dt;
            cmbLotes.DisplayMember = "Nome";
            cmbLotes.ValueMember = "ID";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBrinco.Text) || cmbLotes.SelectedValue == null)
            {
                MessageBox.Show("Preencha todos os campos obrigatórios.");
                return;
            }
            string query = "INSERT INTO Animais (LoteID, Brinco, Sexo, Idade, Raca, Peso, DataNascimento) VALUES (@LoteID, @Brinco, @Sexo, @Idade, @Raca, @Peso, @DataNascimento)";
            DatabaseHelper.ExecuteNonQuery(query,
                new SQLiteParameter("@LoteID", cmbLotes.SelectedValue),
                new SQLiteParameter("@Brinco", txtBrinco.Text),
                new SQLiteParameter("@Sexo", cboSexo.Text),
                new SQLiteParameter("@Idade", int.Parse(txtIdade.Text)),
                new SQLiteParameter("@Raca", txtRaca.Text),
                new SQLiteParameter("@Peso", double.Parse(txtPeso.Text)),
                new SQLiteParameter("@DataNascimento", dtpNascimento.Value));
            MessageBox.Show("Animal adicionado!");
            this.Close();
        }
    }
}
