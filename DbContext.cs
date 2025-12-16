using Azure;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE303DB;

public class DbContext
{
    private string _connectionString;

    public DbContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void Create (string tableName, string name, string surname)
    {
        using SqlConnection connection = new SqlConnection(_connectionString);

        string query = $"INSERT INTO {tableName} (Name, Surname) VALUES (@Name, @Surname)";
        using SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@Name", name);
        command.Parameters.AddWithValue("@Surname", surname);

        connection.Open();
        command.ExecuteNonQuery();
    }

    public void Update(string tableName, int id, string name, string surname)
    {
        using SqlConnection connection = new SqlConnection(_connectionString);

        string query = $"UPDATE {tableName} SET Name=@name, Surname=@surname WHERE Id=@id";

        using SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@name", name);
        command.Parameters.AddWithValue("@surname", surname);

        connection.Open();
        command.ExecuteNonQuery();
    }

    public void Delete(string tableName, int id)
    {
        using SqlConnection connection = new SqlConnection(_connectionString);

        string query = $"DELETE FROM {tableName} WHERE Id=@id";

        using SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@id", id);

        connection.Open();
        command.ExecuteNonQuery();
    }

    public DataTable SelectAll(string tableName)
    {
        using SqlConnection connection = new SqlConnection(_connectionString);

        string query = $"SELECT * FROM {tableName}";
        using SqlCommand command = new SqlCommand(query, connection);

        SqlDataAdapter adapter = new SqlDataAdapter(command);
        DataTable table = new DataTable();
        adapter.Fill(table);

        return table;
    }

    public DataTable SelectById(string tableName, int id)
    {
        using SqlConnection connection = new SqlConnection(_connectionString);

        string query = $"SELECT * FROM {tableName} WHERE Id=@id";
        using SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@id", id);

        SqlDataAdapter adapter = new SqlDataAdapter(command);
        DataTable table = new DataTable();
        adapter.Fill(table);

        return table;
    }

    public DataTable SearchByName(string tableName, string name)
    {
        using SqlConnection connection = new SqlConnection(_connectionString);

        string query = $"SELECT * FROM {tableName} WHERE Name LIKE @name";
        using SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@name", "%" + name + "%");

        SqlDataAdapter adapter = new SqlDataAdapter(command);
        DataTable table = new DataTable();
        adapter.Fill(table);

        return table;
    }
}
