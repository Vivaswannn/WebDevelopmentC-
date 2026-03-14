using Hospital.Core.Entities;
using Hospital.Core.Exceptions;
using Hospital.Core.Interfaces;
using Hospital.Infrastructure.Logging;
using Microsoft.Data.SqlClient;

namespace Hospital.Infrastructure.Repositories
{
    public class PatientRepositoryADO : IRepository<Patient>
    {
        private readonly string _connectionString;

        public PatientRepositoryADO(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void Add(Patient patient)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = @"INSERT INTO Patients (Name, Age, Condition, AppointmentDate, DoctorId) 
                                 VALUES (@Name, @Age, @Condition, @AppointmentDate, @DoctorId)";
                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", patient.Name);
                cmd.Parameters.AddWithValue("@Age", patient.Age);
                cmd.Parameters.AddWithValue("@Condition", patient.Condition);
                cmd.Parameters.AddWithValue("@AppointmentDate", patient.AppointmentDate);
                cmd.Parameters.AddWithValue("@DoctorId", patient.DoctorId);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("Failed to add patient to database.", ex);
            }
        }

        public List<Patient> GetAll()
        {
            List<Patient> patients = new List<Patient>();

            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = @"SELECT p.PatientId, p.Name, p.Age, p.Condition, p.AppointmentDate, p.DoctorId,
                                        d.Name AS DoctorName
                                 FROM Patients p
                                 LEFT JOIN Doctors d ON p.DoctorId = d.DoctorId";
                using SqlCommand cmd = new SqlCommand(query, conn);
                using SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    patients.Add(new Patient
                    {
                        PatientId = (int)reader["PatientId"],
                        Name = reader["Name"].ToString(),
                        Age = (int)reader["Age"],
                        Condition = reader["Condition"].ToString(),
                        AppointmentDate = (DateTime)reader["AppointmentDate"],
                        DoctorId = (int)reader["DoctorId"]
                    });
                }
            }
            catch (SqlException ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("Failed to retrieve patients from database.", ex);
            }

            return patients;
        }

        public Patient GetById(int id)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = "SELECT * FROM Patients WHERE PatientId = @Id";
                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                using SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Patient
                    {
                        PatientId = (int)reader["PatientId"],
                        Name = reader["Name"].ToString(),
                        Age = (int)reader["Age"],
                        Condition = reader["Condition"].ToString(),
                        AppointmentDate = (DateTime)reader["AppointmentDate"],
                        DoctorId = (int)reader["DoctorId"]
                    };
                }

                throw new PatientNotFoundException($"Patient with ID {id} not found.");
            }
            catch (SqlException ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("Failed to retrieve patient from database.", ex);
            }
        }

        public void Update(Patient patient)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = @"UPDATE Patients 
                                 SET Name=@Name, Age=@Age, Condition=@Condition 
                                 WHERE PatientId=@Id";
                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", patient.Name);
                cmd.Parameters.AddWithValue("@Age", patient.Age);
                cmd.Parameters.AddWithValue("@Condition", patient.Condition);
                cmd.Parameters.AddWithValue("@Id", patient.PatientId);

                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                    throw new PatientNotFoundException($"Patient with ID {patient.PatientId} not found.");
            }
            catch (SqlException ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("Failed to update patient.", ex);
            }
        }

        public void Delete(int id)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = "DELETE FROM Patients WHERE PatientId=@Id";
                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                    throw new PatientNotFoundException($"Patient with ID {id} not found.");
            }
            catch (SqlException ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("Failed to delete patient.", ex);
            }
        }
    }
}
