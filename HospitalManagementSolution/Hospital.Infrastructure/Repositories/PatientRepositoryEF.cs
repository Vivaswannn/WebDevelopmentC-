using Hospital.Core.Entities;
using Hospital.Core.Exceptions;
using Hospital.Core.Interfaces;
using Hospital.Infrastructure.Data;
using Hospital.Infrastructure.Logging;
using Microsoft.EntityFrameworkCore;

namespace Hospital.Infrastructure.Repositories
{
    public class PatientRepositoryEF : IRepository<Patient>
    {
        private readonly AppDbContext _context;

        public PatientRepositoryEF(AppDbContext context)
        {
            _context = context;
        }

        public void Add(Patient patient)
        {
            try
            {
                _context.Patients.Add(patient);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("EF Core failed to add patient.", ex);
            }
        }

        public List<Patient> GetAll()
        {
            try
            {
                // Include() = JOIN — loads Doctor along with each Patient
                return _context.Patients.Include(p => p.Doctor).ToList();
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("EF Core failed to retrieve patients.", ex);
            }
        }

        public Patient GetById(int id)
        {
            try
            {
                Patient patient = _context.Patients
                    .Include(p => p.Doctor)
                    .FirstOrDefault(p => p.PatientId == id);

                if (patient == null)
                    throw new PatientNotFoundException($"Patient with ID {id} not found.");

                return patient;
            }
            catch (PatientNotFoundException) { throw; }
            catch (Exception ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("EF Core failed to retrieve patient.", ex);
            }
        }

        public void Update(Patient patient)
        {
            try
            {
                Patient existing = GetById(patient.PatientId);
                existing.Name = patient.Name;
                existing.Age = patient.Age;
                existing.Condition = patient.Condition;
                existing.AppointmentDate = patient.AppointmentDate;
                _context.SaveChanges();
            }
            catch (PatientNotFoundException) { throw; }
            catch (Exception ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("EF Core failed to update patient.", ex);
            }
        }

        public void Delete(int id)
        {
            try
            {
                Patient patient = GetById(id);
                _context.Patients.Remove(patient);
                _context.SaveChanges();
            }
            catch (PatientNotFoundException) { throw; }
            catch (Exception ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("EF Core failed to delete patient.", ex);
            }
        }

        // ─── LINQ QUERY 1: Find Patient by Name (Case Insensitive) ───
        public Patient FindByName(string name)
        {
            try
            {
                Patient patient = _context.Patients
                    .Include(p => p.Doctor)
                    .Where(p => p.Name.ToLower() == name.ToLower())
                    .FirstOrDefault();

                if (patient == null)
                    throw new PatientNotFoundException($"Patient '{name}' not found.");

                return patient;
            }
            catch (PatientNotFoundException) { throw; }
            catch (Exception ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("EF Core failed to find patient by name.", ex);
            }
        }

        // ─── LINQ QUERY 2: Get Patients by Doctor ID ─────────────────
        public List<Patient> GetPatientsByDoctor(int doctorId)
        {
            try
            {
                return _context.Patients
                    .Include(p => p.Doctor)
                    .Where(p => p.DoctorId == doctorId)
                    .ToList();
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("EF Core failed to get patients by doctor.", ex);
            }
        }
    }
}
