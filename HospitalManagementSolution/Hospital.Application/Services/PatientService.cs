using Hospital.Core.Entities;
using Hospital.Core.Exceptions;
using Hospital.Core.Interfaces;
using Hospital.Infrastructure.Repositories;

namespace Hospital.Application.Services
{
    public class PatientService : IPatientService
    {
        private readonly PatientRepositoryEF _patientRepository;
        private readonly DoctorRepositoryEF _doctorRepository;

        public PatientService(PatientRepositoryEF patientRepository, DoctorRepositoryEF doctorRepository)
        {
            _patientRepository = patientRepository;
            _doctorRepository = doctorRepository;
        }

        public void AddPatient(string name, int age, string condition, DateTime appointmentDate, int doctorId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new PatientNotFoundException("Patient name cannot be empty.");

            if (age <= 0)
                throw new PatientNotFoundException("Age must be greater than 0.");

            if (appointmentDate.Date < DateTime.Today)
                throw new PatientNotFoundException("Appointment date cannot be in the past.");

            // Doctor must exist
            Doctor? doctor = _doctorRepository.GetById(doctorId);
            if (doctor == null)
                throw new InvalidDoctorException($"Doctor with ID {doctorId} does not exist.");

            Patient patient = new Patient
            {
                Name = name,
                Age = age,
                Condition = condition,
                AppointmentDate = appointmentDate,
                DoctorId = doctorId
            };

            _patientRepository.Add(patient);
        }

        public List<Patient> GetAllPatients()
        {
            return _patientRepository.GetAll();
        }

        public Patient? FindPatientByName(string name)
        {
            return _patientRepository.FindByName(name);
        }

        public void EditPatient(int patientId, string name, int age, string condition)
        {
            Patient? existing = _patientRepository.GetById(patientId);
            if (existing == null)
                throw new PatientNotFoundException($"Patient with ID {patientId} not found.");

            if (string.IsNullOrWhiteSpace(name))
                throw new PatientNotFoundException("Patient name cannot be empty.");

            if (age <= 0)
                throw new PatientNotFoundException("Age must be greater than 0.");

            existing.Name = name;
            existing.Age = age;
            existing.Condition = condition;

            _patientRepository.Update(existing);
        }

        public void DeletePatient(int patientId)
        {
            _patientRepository.Delete(patientId);
        }

        // LINQ: Get Patients by Doctor
        public List<Patient> GetPatientsByDoctor(int doctorId)
        {
            return _patientRepository.GetPatientsByDoctor(doctorId);
        }
    }
}