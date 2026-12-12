using MySql.Data.MySqlClient;
using System;

public class DatabaseHelper
{
    // Update with your actual credentials
    string connectionString = "Server=localhost;Database=CyberSecurityChatbotDB;Uid=root;Pwd=Khumagadi@10;";

    public void AddTask(string title, string description, DateTime? reminder)
    {
        using (MySqlConnection conn = new MySqlConnection(connectionString))
        {
            conn.Open();
            string query = "INSERT INTO UserTasks (Title, Description, ReminderDate) VALUES (@title, @desc, @date)";
            MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@title", title);
            cmd.Parameters.AddWithValue("@desc", description);
            cmd.Parameters.AddWithValue("@date", reminder ?? (object)DBNull.Value);
            cmd.ExecuteNonQuery();
        }
    }
    public void DeleteTask(int id)
    {
        using (MySqlConnection conn = new MySqlConnection(connectionString))
        {
            conn.Open();
            string query = "DELETE FROM UserTasks WHERE Id = @id";
            MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }

    public void MarkTaskCompleted(int id)
    {
        using (MySqlConnection conn = new MySqlConnection(connectionString))
        {
            conn.Open();
            string query = "UPDATE UserTasks SET IsCompleted = 1 WHERE Id = @id";
            MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
    public void UpdateReminder(string title, DateTime date)
    {
        using (MySqlConnection conn = new MySqlConnection(connectionString))
        {
            conn.Open();
            string query = "UPDATE UserTasks SET ReminderDate = @date WHERE Title = @title";
            MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@date", date);
            cmd.Parameters.AddWithValue("@title", title);
            cmd.ExecuteNonQuery();
        }
    }
}