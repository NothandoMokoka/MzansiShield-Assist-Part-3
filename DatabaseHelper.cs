using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace MzansiShield
{
    public class DatabaseHelper
    {
        private string connectionString = "server=localhost;database=mzansishield;uid=root;pwd=Mzansi@123##*;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        // ================= ADD TASK =================
        public void AddTask(string title, string description, string reminder)
        {
            using (var conn = GetConnection())
            {
                conn.Open();

                string query = "INSERT INTO tasks (title, description, reminder, status) VALUES (@title, @desc, @reminder, 'Pending')";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@title", title);
                    cmd.Parameters.AddWithValue("@desc", description);

                    if (string.IsNullOrEmpty(reminder))
                        cmd.Parameters.AddWithValue("@reminder", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@reminder", reminder);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ================= GET TASKS =================
        public List<string> GetTasks()
        {
            List<string> tasks = new List<string>();

            using (var conn = GetConnection())
            {
                conn.Open();

                string query = "SELECT * FROM tasks";

                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tasks.Add(
                            $"ID: {reader["id"]} | {reader["title"]} | {reader["description"]} | Status: {reader["status"]}"
                        );
                    }
                }
            }

            return tasks;
        }

        // ================= DELETE TASK =================
        public void DeleteTask(int id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();

                string query = "DELETE FROM tasks WHERE id = @id";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ================= COMPLETE TASK =================
        public void CompleteTask(int id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();

                string query = "UPDATE tasks SET status = 'Completed' WHERE id = @id";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}