using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoRioMuqui
{
    public class ReportHelper
    {
        // Relatório de nascimentos por período
        public static DataTable GetNascimentosReport(DateTime startDate, DateTime endDate)
        {
            string query = "SELECT Brinco, Sexo, Raca, DataNascimento FROM Animais WHERE DataNascimento BETWEEN @Start AND @End";
            return DatabaseHelper.ExecuteQuery(query,
                new SQLiteParameter("@Start", startDate),
                new SQLiteParameter("@End", endDate));
        }
        // Relatório de evolução de idade (calcula idade atual baseada em DataNascimento)
        public static DataTable GetEvolucaoIdadeReport()
        {
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT Brinco, DataNascimento FROM Animais");
            dt.Columns.Add("IdadeAtualMeses", typeof(int));
            foreach (DataRow row in dt.Rows)
            {
                DateTime nascimento = Convert.ToDateTime(row["DataNascimento"]);
                int idadeMeses = (DateTime.Now.Year - nascimento.Year) * 12 + DateTime.Now.Month - nascimento.Month;
                row["IdadeAtualMeses"] = idadeMeses;
            }
            return dt;
        }

        // Impressão básica (desenha tabela na página)
        public static void PrintReport(DataTable data, string title)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += (sender, e) =>
            {
                Graphics g = e.Graphics;
                Font font = new Font("Arial", 10);
                float y = 50;
                g.DrawString(title, new Font("Arial", 14, FontStyle.Bold), Brushes.Black, 50, y);
                y += 30;
                foreach (DataColumn col in data.Columns)
                {
                    g.DrawString(col.ColumnName, font, Brushes.Black, 50, y);
                    y += 20;
                }
                y += 10;
                foreach (DataRow row in data.Rows)
                {
                    string line = string.Join(" | ", row.ItemArray);
                    g.DrawString(line, font, Brushes.Black, 50, y);
                    y += 20;
                    if (y > e.PageBounds.Height - 50) break; // Quebra de página simples
                }
            };
            PrintDialog pdialog = new PrintDialog();
            if (pdialog.ShowDialog() == DialogResult.OK)
            {
                pd.Print();
            }
        }
    }
}
