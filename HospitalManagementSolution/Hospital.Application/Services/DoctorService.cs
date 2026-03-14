using Hospital.Core.Entities;
using Hospital.Core.Exceptions;
using Hospital.Core.Interfaces;
using Hospital.Infrastructure.Repositories;

namespace Hospital.Application.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly DoctorRepositoryEF _doctorRepository;

        public DoctorService(DoctorRepositoryEF doctorRepository)
        {
            _doctorRepository = doctorRepository;
        }

        public void AddDoctor(string name, string specialization, decimal consultationFee)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidDoctorException("Doctor name cannot be empty.");

            if (string.IsNullOrWhiteSpace(specialization))
                throw new InvalidDoctorException("Specialization cannot be empty.");

            if (consultationFee <= 0)
                throw new InvalidDoctorException("Consultation fee must be greater than 0.");

            Doctor doctor = new Doctor
            {
                Name = name,
                Specialization = specialization,
                ConsultationFee = consultationFee
            };

            _doctorRepository.Add(doctor);
        }

        public List<Doctor> GetDoctors()
        {
            return _doctorRepository.GetAll();
        }

        // LINQ: Sort by Fee
        public List<Doctor> GetDoctorsSortedByFee()
        {
            return _doctorRepository.GetDoctorsSortedByFee();
        }

        // LINQ: Include Patients (Join)
        public List<Doctor> GetDoctorsWithPatients()
        {
            return _doctorRepository.GetDoctorsWithPatients();
        }
    }
}