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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Gerenciamento de Gado de Corte";
            DatabaseHelper.InitializeDatabase();
            LoadLotes();
            btnRegistraMortalidade.Text = "Registrar Mortalidade";
        }

        private void LoadLotes()
        {
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT ID, Nome FROM Lotes");  // Especifique colunas para garantir
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Tabela Lotes está vazia. Adicione lotes primeiro.");
                return;
            }

            // Debug: Verifique a estrutura da DataTable
            // MessageBox.Show($"Colunas em dt: {string.Join(", ", dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName))}\nPrimeira linha: ID={dt.Rows[0]["ID"]}, Nome={dt.Rows[0]["Nome"]}");

            dgvLotes.DataSource = null;  // Limpe antes de reatribuir
            dgvLotes.DataSource = dt;
            dgvLotes.Refresh();  // Force refresh
        }        

        private void LoadAnimais(int loteID)
        {
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT Brinco, Sexo, Idade, Raca, Peso FROM Animais WHERE LoteID = @LoteID",
            new SQLiteParameter("@LoteID", loteID));
            AbateLogic.AddAbateStatus(dt); // Adiciona coluna de prontidão
            dgvAnimais.DataSource = dt;
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            new ReportForm().ShowDialog();
        }

        private void btnAddAnimal_Click(object sender, EventArgs e)
        {
            new AddAnimalForm().ShowDialog();
            LoadLotes(); // Recarrega após adicionar
        }

        private void btnAddLote_Click(object sender, EventArgs e)
        {
            new AddLoteForm().ShowDialog();
            LoadLotes();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dgvLotes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verifique se clicou em uma célula válida (não cabeçalho) e na coluna "Nome" (assumindo índice 1)
            if (e.RowIndex >= 0 && e.ColumnIndex == 1)  // 1 é o índice da coluna "Nome" (0=ID, 1=Nome)
            {
                DataGridViewRow selectedRow = dgvLotes.Rows[e.RowIndex];

                if (selectedRow.Cells[0].Value != null && selectedRow.Cells[0].Value != DBNull.Value)
                {
                    try
                    {
                        int loteID = Convert.ToInt32(selectedRow.Cells[0].Value);
                        LoadAnimais(loteID);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erro ao carregar animais: {ex.Message}");  // Mantenha para alertas de erro
                    }
                }
            }
        }

        private void btnRegistraMortalidade_Click(object sender, EventArgs e)
        {
            // --- 1. Obter o Animal Selecionado ---
            // Substituir pela sua lógica real para obter o ID do animal selecionado no grid.
            if (dgvAnimais.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um animal para registrar a morte.", "Aviso");
                return;
            }

            // Supondo que a coluna 0 do seu DataGridView contenha a ID do animal
            int animalId = (int)dgvAnimais.SelectedRows[0].Cells[0].Value;

            // --- 2. Obter Detalhes da Morte (Exemplo de input) ---
            // Em uma aplicação real, você usaria um novo formulário (DeathRegistrationForm) para isso.

            DateTime dataMorte = DateTime.Now;
            string causaMorte = "Desconhecida"; // Valor real viria de um TextBox/ComboBox

            // --- 3. Chamar a Função de Transação ---
            bool sucesso = DatabaseHelper.RegistrarMorte(animalId, dataMorte, causaMorte);

            if (sucesso)
            {
                MessageBox.Show("Morte registrada com sucesso e animal removido do inventário.", "Sucesso");
                // Recarregar os dados do grid principal para refletir a remoção
                // LoadAnimais(currentLoteId); 
            }
            else
            {
                MessageBox.Show("Falha ao registrar a morte. Tente novamente ou verifique o log de erros.", "Erro");
            }
        }
    }
}
