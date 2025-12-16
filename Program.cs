using BE303DB;
using Microsoft.Data.SqlClient;
using System.Data;

Console.WriteLine("Hello, World!");

string connectionString =
    "Server=DESKTOP-6IFI2CF\\SQLEXPRESS;Database=BE303DB;Trusted_Connection=True;TrustServerCertificate=True;";

//using (SqlConnection conn = new SqlConnection(connectionString))
//{
//    conn.Open();
//    string query = "SELECT * FROM Students";
//    using (SqlCommand cmd = new (query, conn))
//    {
//        using (SqlDataReader reader = cmd.ExecuteReader())
//        {
//            while (reader.Read())
//            {
//                Console.WriteLine($"{reader["Id"]}-{reader["Name"]} {reader["Surname"]}");
//            }
//        }
//    }

//};

DbContext db = new DbContext(connectionString);

string tableName = "Students"; // sənin table adı

// 3. CREATE test
//db.Create(tableName, "Aydan", "Esgerzade");
//Console.WriteLine("New student is added");


//DataTable allStudents = db.SelectAll(tableName);
//Console.WriteLine("All Students:");
//foreach (DataRow row in allStudents.Rows)
//{
//    Console.WriteLine($"{row["Id"]} - {row["Name"]} {row["Surname"]}");
//}

//DataTable searchResult = db.SearchByName(tableName, "Omer");
//Console.WriteLine("Search By Name (Omer):");
//foreach (DataRow row in searchResult.Rows)
//{
//    Console.WriteLine($"{row["Id"]} - {row["Name"]} {row["Surname"]}");
//}

//DataTable studentById = db.SelectById(tableName, 1);
//Console.WriteLine("Select By Id (1):");
//foreach (DataRow row in studentById.Rows)
//{
//    Console.WriteLine($"{row["Id"]} - {row["Name"]} {row["Surname"]}");
//}

//db.Update(tableName, 1, "Omer", "Gadirli");
//Console.WriteLine("Student is updated");

db.Delete(tableName, 1);
Console.WriteLine("Student is deleted");
