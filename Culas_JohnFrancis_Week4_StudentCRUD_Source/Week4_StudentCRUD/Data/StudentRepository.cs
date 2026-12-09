using Microsoft.Data.SqlClient;
using System.Data;

namespace Week4_StudentCRUD.Data
{
    public sealed class StudentRepository
    {
        // Local test database only. Do not put real credentials or production secrets here.
        private const string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=ITELEC2_Week4_Test;Integrated Security=true;TrustServerCertificate=true;";

        public int Add(string fullName, string course, int yearLevel)
        {
            const string sql = @"
INSERT INTO dbo.Students (FullName, Course, YearLevel)
VALUES (@FullName, @Course, @YearLevel);";

            using var connection = new SqlConnection(ConnectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = fullName;
            command.Parameters.Add("@Course", SqlDbType.NVarChar, 20).Value = course;
            command.Parameters.Add("@YearLevel", SqlDbType.Int).Value = yearLevel;
            connection.Open();
            return command.ExecuteNonQuery();
        }

        public DataTable GetAll()
        {
            const string sql = @"
SELECT StudentId, FullName, Course, YearLevel
FROM dbo.Students
ORDER BY StudentId;";

            using var connection = new SqlConnection(ConnectionString);
            using var command = new SqlCommand(sql, connection);
            using var adapter = new SqlDataAdapter(command);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public int Update(int studentId, string fullName, string course, int yearLevel)
        {
            const string sql = @"
UPDATE dbo.Students
SET FullName = @FullName,
    Course = @Course,
    YearLevel = @YearLevel
WHERE StudentId = @StudentId;";

            using var connection = new SqlConnection(ConnectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = fullName;
            command.Parameters.Add("@Course", SqlDbType.NVarChar, 20).Value = course;
            command.Parameters.Add("@YearLevel", SqlDbType.Int).Value = yearLevel;
            command.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;
            connection.Open();
            return command.ExecuteNonQuery();
        }

        public int Delete(int studentId)
        {
            const string sql = @"
DELETE FROM dbo.Students
WHERE StudentId = @StudentId;";

            using var connection = new SqlConnection(ConnectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;
            connection.Open();
            return command.ExecuteNonQuery();
        }
    }
}
