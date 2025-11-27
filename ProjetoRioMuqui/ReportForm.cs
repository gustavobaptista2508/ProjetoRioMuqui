using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoRioMuqui
{
    public partial class ReportForm : Form
    {
        public ReportForm()
        {
            InitializeComponent();
            this.Text = "Relatórios";
            btnNascimentos.Text = "Relatório de Nascimentos";
            btnEvolucao.Text = "Relatório de Evolução de Idade";
            btnPrint.Text = "Imprimir";
            btnMortalidade.Text = "Relatório de Mortalidade";
        }

        private void btnNascimentos_Click(object sender, EventArgs e)
        {
            // Definir o período de filtro, como já estava
            DateTime start = DateTime.Now.AddMonths(-6); // Exemplo: últimos 6 meses
            DateTime end = DateTime.Now;

            // Criar um DataSet para armazenar ambas as tabelas (Bovinos e Bubalinos)
            DataSet ds = new DataSet("RelatorioNascimentos");

            // ** USO DO PLUGIN **
            // Chamar o plugin para gerar a tabela de Bovinos
            DataTable dtBovinos = RelatorioGadoPlugin.GetNascimentosReport("Bovino", start, end);
            dtBovinos.TableName = "Nascimento de bovinos";
            ds.Tables.Add(dtBovinos);

            // Chamar o plugin para gerar a tabela de Bubalinos (Se o seu sistema suportar)
            DataTable dtBubalinos = RelatorioGadoPlugin.GetNascimentosReport("Bubalino", start, end);
            dtBubalinos.TableName = "Nascimento de bubalinos";
            ds.Tables.Add(dtBubalinos);

            // Para exibição, vamos mostrar apenas a de Bovinos no DataGridView
            // No mundo real, você usaria um controle mais complexo (como um Report Viewer)
            // para mostrar as três tabelas juntas.
            dgvReport.DataSource = dtBovinos;

            // - codigo antigo - //
            //DateTime start = DateTime.Now.AddMonths(-6); // Exemplo: últimos 6 meses
            //DateTime end = DateTime.Now;
            //DataTable dt = ReportHelper.GetNascimentosReport(start, end);
            //dgvReport.DataSource = dt;
        }

        private void btnEvolucao_Click(object sender, EventArgs e)
        {
            DataTable dt = ReportHelper.GetEvolucaoIdadeReport();
            dgvReport.DataSource = dt;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvReport.DataSource != null)
            {
                ReportHelper.PrintReport((DataTable)dgvReport.DataSource, "Relatório");
            }
        }

        // NOVO MÉTODO: Para exibir o Relatório de Mortalidade
        private void btnMortalidade_Click(object sender, EventArgs e)
        {
            DateTime start = DateTime.Now.AddMonths(-12);
            DateTime end = DateTime.Now;

            // 🎯 Uso do Plugin de Gado para Mortalidade
            DataTable dtMortalidade = RelatorioGadoPlugin.GetMortalidadeReport(start, end);

            dgvReport.DataSource = dtMortalidade;
            dgvReport.Text = "Mortalidade de Bovinos e Bubalinos"; // Título para o relatório
            dgvReport.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }
    }
}
