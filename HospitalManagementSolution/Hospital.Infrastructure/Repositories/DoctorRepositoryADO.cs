using Hospital.Core.Entities;
using Hospital.Core.Exceptions;
using Hospital.Core.Interfaces;
using Hospital.Infrastructure.Data;
using Hospital.Infrastructure.Logging;
using Microsoft.Data.SqlClient;

namespace Hospital.Infrastructure.Repositories
{
    public class DoctorRepositoryADO : IRepository<Doctor>
    {
        private readonly string _connectionString;

        public DoctorRepositoryADO(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void Add(Doctor doctor)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = "INSERT INTO Doctors (Name, Specialization, ConsultationFee) VALUES (@Name, @Specialization, @Fee)";
                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", doctor.Name);
                cmd.Parameters.AddWithValue("@Specialization", doctor.Specialization);
                cmd.Parameters.AddWithValue("@Fee", doctor.ConsultationFee);

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("Failed to add doctor to database.", ex);
            }
        }

        public List<Doctor> GetAll()
        {
            List<Doctor> doctors = new List<Doctor>();

            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = "SELECT DoctorId, Name, Specialization, ConsultationFee FROM Doctors";
                using SqlCommand cmd = new SqlCommand(query, conn);
                using SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    doctors.Add(new Doctor
                    {
                        DoctorId = (int)reader["DoctorId"],
                        Name = reader["Name"].ToString(),
                        Specialization = reader["Specialization"].ToString(),
                        ConsultationFee = (decimal)reader["ConsultationFee"]
                    });
                }
            }
            catch (SqlException ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("Failed to retrieve doctors from database.", ex);
            }

            return doctors;
        }

        public Doctor GetById(int id)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = "SELECT DoctorId, Name, Specialization, ConsultationFee FROM Doctors WHERE DoctorId = @Id";
                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                using SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Doctor
                    {
                        DoctorId = (int)reader["DoctorId"],
                        Name = reader["Name"].ToString(),
                        Specialization = reader["Specialization"].ToString(),
                        ConsultationFee = (decimal)reader["ConsultationFee"]
                    };
                }

                throw new DoctorNotFoundException($"Doctor with ID {id} not found.");
            }
            catch (SqlException ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("Failed to retrieve doctor from database.", ex);
            }
        }

        public void Update(Doctor doctor)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = "UPDATE Doctors SET Name=@Name, Specialization=@Specialization, ConsultationFee=@Fee WHERE DoctorId=@Id";
                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", doctor.Name);
                cmd.Parameters.AddWithValue("@Specialization", doctor.Specialization);
                cmd.Parameters.AddWithValue("@Fee", doctor.ConsultationFee);
                cmd.Parameters.AddWithValue("@Id", doctor.DoctorId);

                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                    throw new DoctorNotFoundException($"Doctor with ID {doctor.DoctorId} not found.");
            }
            catch (SqlException ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("Failed to update doctor.", ex);
            }
        }

        public void Delete(int id)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                conn.Open();

                string query = "DELETE FROM Doctors WHERE DoctorId=@Id";
                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                    throw new DoctorNotFoundException($"Doctor with ID {id} not found.");
            }
            catch (SqlException ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("Failed to delete doctor.", ex);
            }
        }
    }
}
