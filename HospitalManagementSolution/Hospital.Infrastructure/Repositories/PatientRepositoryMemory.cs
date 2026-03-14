using Hospital.Core.Entities;
using Hospital.Core.Exceptions;
using Hospital.Core.Interfaces;

namespace Hospital.Infrastructure.Repositories
{
    public class PatientRepositoryMemory : IRepository<Patient>
    {
        private static List<Patient> _patients = new List<Patient>();
        private static int _nextId = 1;

        public void Add(Patient patient)
        {
            patient.PatientId = _nextId++;
            _patients.Add(patient);
        }

        public List<Patient> GetAll()
        {
            return _patients;
        }

        public Patient GetById(int id)
        {
            Patient patient = _patients.FirstOrDefault(p => p.PatientId == id);
            if (patient == null)
                throw new PatientNotFoundException($"Patient with ID {id} not found.");
            return patient;
        }

        public void Update(Patient updatedPatient)
        {
            Patient existing = GetById(updatedPatient.PatientId);
            existing.Name = updatedPatient.Name;
            existing.Age = updatedPatient.Age;
            existing.Condition = updatedPatient.Condition;
            existing.AppointmentDate = updatedPatient.AppointmentDate;
        }

        public void Delete(int id)
        {
            Patient patient = GetById(id);
            _patients.Remove(patient);
        }

        public Patient FindByName(string name)
        {
            Patient patient = _patients
                .FirstOrDefault(p => p.Name.ToLower() == name.ToLower());
            if (patient == null)
                throw new PatientNotFoundException($"Patient '{name}' not found.");
            return patient;
        }
    }
}
