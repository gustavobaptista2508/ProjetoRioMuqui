using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.Sqlite;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoRioMuqui
{
    public class DatabaseHelper
    {
        //private static string connectionString = "Data Source=gado.db;Version=3;";
        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection("Data Source=gado.db");
        }
        // Método para criar tabelas se não existirem
        public static void InitializeDatabase()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string createLotes = @"CREATE TABLE IF NOT EXISTS Lotes (
                ID INTEGER PRIMARY KEY AUTOINCREMENT,
                Nome TEXT NOT NULL
            );";
                string createAnimais = @"CREATE TABLE IF NOT EXISTS Animais (
                ID INTEGER PRIMARY KEY AUTOINCREMENT,
                LoteID INTEGER NOT NULL,
                Brinco TEXT UNIQUE NOT NULL,
                Sexo TEXT NOT NULL,
                Idade INTEGER NOT NULL,  -- Em meses
                Raca TEXT NOT NULL,
                Peso REAL NOT NULL,
                DataNascimento DATE NOT NULL,
                FOREIGN KEY(LoteID) REFERENCES Lotes(ID)
            );";
                // Tabela Mortes: Armazena o registro de mortalidade (necessário para o Relatório de Mortalidade).
                string createMortesTable = @"
            CREATE TABLE IF NOT EXISTS Mortes (
                ID INTEGER PRIMARY KEY AUTOINCREMENT,
                AnimalID INTEGER NOT NULL,
                DataMorte TEXT NOT NULL,
                Causa TEXT,
                FOREIGN KEY (AnimalID) REFERENCES Animais(ID)
            );";
                using (var cmd = new SQLiteCommand(createMortesTable, conn)) cmd.ExecuteNonQuery();
                using (var cmd = new SQLiteCommand(createLotes, conn)) cmd.ExecuteNonQuery();
                using (var cmd = new SQLiteCommand(createAnimais, conn)) cmd.ExecuteNonQuery();
            }
        }

        // Método auxiliar para executar queries não-select
        public static void ExecuteNonQuery(string query, params SQLiteParameter[] parameters)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddRange(parameters);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        // Método auxiliar para queries select
        public static DataTable ExecuteQuery(string query, params SQLiteParameter[] parameters)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddRange(parameters);
                    using (var adapter = new SQLiteDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        /// <summary>
        /// Registra a morte de um animal em uma transação, movendo-o da tabela Animais para a tabela Mortes.
        /// </summary>
        /// <param name="animalId">ID do animal na tabela Animais.</param>
        /// <param name="dataMorte">Data em que a morte ocorreu.</param>
        /// <param name="causa">Causa da morte (opcional).</param>
        /// <returns>True se a operação for bem-sucedida, False caso contrário.</returns>
        public static bool RegistrarMorte(int animalId, DateTime dataMorte, string causa)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                // Inicia a transação
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. INSERIR na tabela Mortes
                        string insertMortesSql = @"
                        INSERT INTO Mortes (AnimalID, DataMorte, Causa)
                        VALUES (@AnimalID, @DataMorte, @Causa);";

                        using (var cmd = new SQLiteCommand(insertMortesSql, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@AnimalID", animalId);
                            // Armazenamos a data no formato TEXT (YYYY-MM-DD)
                            cmd.Parameters.AddWithValue("@DataMorte", dataMorte.ToString("yyyy-MM-dd"));
                            cmd.Parameters.AddWithValue("@Causa", causa ?? (object)DBNull.Value);

                            cmd.ExecuteNonQuery();
                        }

                        // 2. REMOVER da tabela Animais (Inventário de vivos)
                        string deleteAnimalSql = "DELETE FROM Animais WHERE ID = @AnimalID;";

                        using (var cmd = new SQLiteCommand(deleteAnimalSql, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@AnimalID", animalId);
                            cmd.ExecuteNonQuery();
                        }

                        // Se ambas as operações tiveram sucesso, commitamos (salvamos) as alterações
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        // Em caso de erro, desfazemos as alterações (rollback)
                        transaction.Rollback();
                        // Log do erro (substituir por sua lógica de logging)
                        Console.WriteLine($"Erro ao registrar morte: {ex.Message}");
                        return false;
                    }
                }
            }
        }
    }
}
