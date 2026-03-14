using Hospital.Core.Entities;
using Hospital.Core.Exceptions;
using Hospital.Core.Interfaces;
using Hospital.Infrastructure.Data;
using Hospital.Infrastructure.Logging;
using Microsoft.EntityFrameworkCore;

namespace Hospital.Infrastructure.Repositories
{
    public class DoctorRepositoryEF : IRepository<Doctor>
    {
        private readonly AppDbContext _context;

        public DoctorRepositoryEF(AppDbContext context)
        {
            _context = context;
        }

        public void Add(Doctor doctor)
        {
            try
            {
                _context.Doctors.Add(doctor);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("EF Core failed to add doctor.", ex);
            }
        }

        public List<Doctor> GetAll()
        {
            try
            {
                return _context.Doctors.ToList();
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("EF Core failed to retrieve doctors.", ex);
            }
        }

        public Doctor GetById(int id)
        {
            try
            {
                Doctor doctor = _context.Doctors
                    .FirstOrDefault(d => d.DoctorId == id);

                if (doctor == null)
                    throw new DoctorNotFoundException($"Doctor with ID {id} not found.");

                return doctor;
            }
            catch (DoctorNotFoundException) { throw; }
            catch (Exception ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("EF Core failed to retrieve doctor.", ex);
            }
        }

        public void Update(Doctor doctor)
        {
            try
            {
                Doctor existing = GetById(doctor.DoctorId);
                existing.Name = doctor.Name;
                existing.Specialization = doctor.Specialization;
                existing.ConsultationFee = doctor.ConsultationFee;
                _context.SaveChanges();
            }
            catch (DoctorNotFoundException) { throw; }
            catch (Exception ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("EF Core failed to update doctor.", ex);
            }
        }

        public void Delete(int id)
        {
            try
            {
                Doctor doctor = GetById(id);
                _context.Doctors.Remove(doctor);
                _context.SaveChanges();
            }
            catch (DoctorNotFoundException) { throw; }
            catch (Exception ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("EF Core failed to delete doctor.", ex);
            }
        }

        // ─── LINQ QUERY 3: Sort Doctors by Consultation Fee ──────────
        public List<Doctor> GetDoctorsSortedByFee()
        {
            try
            {
                return _context.Doctors
                    .OrderBy(d => d.ConsultationFee)
                    .ToList();
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("EF Core failed to sort doctors.", ex);
            }
        }

        // ─── LINQ QUERY 4: Get Doctors with Their Patients (Include/Join) ──
        public List<Doctor> GetDoctorsWithPatients()
        {
            try
            {
                return _context.Doctors
                    .Include(d => d.Patients)
                    .ToList();
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                throw new DatabaseConnectionException("EF Core failed to get doctors with patients.", ex);
            }
        }
    }
}
