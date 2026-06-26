using System;
using System.Collections.Generic;
using System.Data.SQLite;  // lets us use SQLite commands
using System.IO;           // lets us work with files

public class DatabaseHelper
{
    // This is the file where SQLite saves all your data
    // It will be created automatically in your project folder
    private string dbPath = "cybersecurity_tasks.db";

    // This is the connection string — tells C# where the database file is
    private string ConnectionString => $"Data Source={dbPath};Version=3;";

    // -------------------------------------------------------
    // CONSTRUCTOR — runs automatically when DatabaseHelper is created
    // Creates the database file and table if they don't exist yet
    // -------------------------------------------------------
    public DatabaseHelper()
    {
        InitialiseDatabase();
    }

    // -------------------------------------------------------
    // Creates the Tasks table if it doesn't exist
    // -------------------------------------------------------
    private void InitialiseDatabase()
    {
        // If the database file doesn't exist, create it
        if (!File.Exists(dbPath))
        {
            SQLiteConnection.CreateFile(dbPath);
        }

        using (var conn = new SQLiteConnection(ConnectionString))
        {
            conn.Open(); // open connection

            // SQL to create the Tasks table
            string query = @"
                CREATE TABLE IF NOT EXISTS Tasks (
                    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title        TEXT NOT NULL,
                    Description  TEXT,
                    ReminderDate TEXT,
                    IsCompleted  INTEGER DEFAULT 0,
                    CreatedAt    TEXT DEFAULT (datetime('now'))
                )";

            using (var cmd = new SQLiteCommand(query, conn))
            {
                cmd.ExecuteNonQuery(); // run the command
            }
        }
    }

    // -------------------------------------------------------
    // ADD a new task to the database
    // -------------------------------------------------------
    public void AddTask(string title, string description, DateTime? reminderDate)
    {
        using (var conn = new SQLiteConnection(ConnectionString))
        {
            conn.Open();

            string query = @"INSERT INTO Tasks (Title, Description, ReminderDate) 
                             VALUES (@title, @desc, @reminder)";

            using (var cmd = new SQLiteCommand(query, conn))
            {
                // @title, @desc, @reminder are safe placeholders
                cmd.Parameters.AddWithValue("@title", title);
                cmd.Parameters.AddWithValue("@desc", description);

                // If no reminder date, store null
                cmd.Parameters.AddWithValue("@reminder",
                    reminderDate.HasValue
                    ? reminderDate.Value.ToString("yyyy-MM-dd")
                    : (object)DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }
    }

    // -------------------------------------------------------
    // GET all tasks from the database
    // -------------------------------------------------------
    public List<TaskItem> GetAllTasks()
    {
        var tasks = new List<TaskItem>(); // empty list to fill up

        using (var conn = new SQLiteConnection(ConnectionString))
        {
            conn.Open();

            string query = "SELECT * FROM Tasks ORDER BY CreatedAt DESC";

            using (var cmd = new SQLiteCommand(query, conn))
            using (var reader = cmd.ExecuteReader()) // reads rows one by one
            {
                while (reader.Read()) // keep reading until no more rows
                {
                    var task = new TaskItem
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Title = reader["Title"].ToString(),
                        Description = reader["Description"].ToString(),
                        IsCompleted = Convert.ToInt32(reader["IsCompleted"]) == 1,
                        CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),

                        // ReminderDate might be empty so check first
                        ReminderDate = reader["ReminderDate"] == DBNull.Value
                                        ? (DateTime?)null
                                        : Convert.ToDateTime(reader["ReminderDate"])
                    };

                    tasks.Add(task); // add task to list
                }
            }
        }

        return tasks; // return the completed list
    }

    // -------------------------------------------------------
    // MARK a task as completed
    // -------------------------------------------------------
    public void CompleteTask(int taskId)
    {
        using (var conn = new SQLiteConnection(ConnectionString))
        {
            conn.Open();

            string query = "UPDATE Tasks SET IsCompleted = 1 WHERE Id = @id";

            using (var cmd = new SQLiteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", taskId);
                cmd.ExecuteNonQuery();
            }
        }
    }

    // -------------------------------------------------------
    // DELETE a task permanently
    // -------------------------------------------------------
    public void DeleteTask(int taskId)
    {
        using (var conn = new SQLiteConnection(ConnectionString))
        {
            conn.Open();

            string query = "DELETE FROM Tasks WHERE Id = @id";

            using (var cmd = new SQLiteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", taskId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}