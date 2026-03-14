using Hospital.Core.Entities;
using Hospital.Core.Exceptions;
using Hospital.Core.Interfaces;

namespace Hospital.Infrastructure.Repositories
{
    public class DoctorRepositoryMemory : IRepository<Doctor>
    {
        private static List<Doctor> _doctors = new List<Doctor>();
        private static int _nextId = 1;

        public void Add(Doctor doctor)
        {
            doctor.DoctorId = _nextId++;
            _doctors.Add(doctor);
        }

        public List<Doctor> GetAll()
        {
            return _doctors;
        }

        public Doctor GetById(int id)
        {
            Doctor doctor = _doctors.FirstOrDefault(d => d.DoctorId == id);
            if (doctor == null)
                throw new DoctorNotFoundException($"Doctor with ID {id} not found.");
            return doctor;
        }

        public void Update(Doctor updatedDoctor)
        {
            Doctor existing = GetById(updatedDoctor.DoctorId);
            existing.Name = updatedDoctor.Name;
            existing.Specialization = updatedDoctor.Specialization;
            existing.ConsultationFee = updatedDoctor.ConsultationFee;
        }

        public void Delete(int id)
        {
            Doctor doctor = GetById(id);
            _doctors.Remove(doctor);
        }
    }
}
