using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoRioMuqui
{
    public class AbateLogic
    {
        // Regra simples: Pronto se idade > 24 meses e peso > 450kg (ajuste conforme necessidade)
        public static bool IsReadyForAbate(int idadeMeses, double peso)
        {
            return idadeMeses > 24 && peso > 450;
        }
        // Método para adicionar coluna de status na DataTable
        public static void AddAbateStatus(DataTable dt)
        {
            dt.Columns.Add("ProntoParaAbate", typeof(bool));
            foreach (DataRow row in dt.Rows)
            {
                int idade = Convert.ToInt32(row["Idade"]);
                double peso = Convert.ToDouble(row["Peso"]);
                row["ProntoParaAbate"] = IsReadyForAbate(idade, peso);
            }
        }
    }
}
