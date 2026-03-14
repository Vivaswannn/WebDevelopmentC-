using Hospital.Application.Services;
using Hospital.Core.Interfaces;
using Hospital.Infrastructure.Data;
using Hospital.Infrastructure.Logging;
using Hospital.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

class Program
{
    static IDoctorService _doctorService = null!;
    static IPatientService _patientService = null!;

    static void Main(string[] args)
    {
        // ── Connection String ──────────────────────────────────────
        string connectionString = "Server=localhost,1433;Database=appdb;User Id=sa;Password=Admin@1234;TrustServerCertificate=True;";

        // ── Dependency Injection Setup ─────────────────────────────
        var services = new ServiceCollection();

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<DoctorRepositoryEF>();
        services.AddScoped<PatientRepositoryEF>();

        services.AddScoped<IDoctorService, DoctorService>();
        services.AddScoped<IPatientService, PatientService>();

        var serviceProvider = services.BuildServiceProvider();

        _doctorService = serviceProvider.GetRequiredService<IDoctorService>();
        _patientService = serviceProvider.GetRequiredService<IPatientService>();

        // ── Menu ───────────────────────────────────────────────────
        Console.WriteLine("========================================");
        Console.WriteLine("   Hospital Management System");
        Console.WriteLine("========================================");

        bool running = true;

        while (running)
        {
            try
            {
                ShowMenu();
                string choice = Console.ReadLine()!;

                switch (choice)
                {
                    case "1": AddDoctorToDB(); break;
                    case "2": ListDoctorsFromDB(); break;
                    case "3": AddPatientToDB(); break;
                    case "4": ListPatientsFromDB(); break;
                    case "5": EditPatientInDB(); break;
                    case "6": DeletePatientFromDB(); break;
                    case "7": FindPatientByName(); break;
                    case "8": GetPatientsByDoctor(); break;
                    case "9": GetDoctorsSortedByFee(); break;
                    case "10": GetDoctorsWithPatients(); break;
                    case "11":
                        running = false;
                        Console.WriteLine("\nGoodbye!\n");
                        break;
                    default:
                        Console.WriteLine("\nInvalid option. Please try again.\n");
                        break;
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                Console.WriteLine($"\nError: {ex.Message}\n");
            }
        }
    }

    static void ShowMenu()
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("  -- EF Core CRUD --");
        Console.WriteLine("  1.  Add Doctor");
        Console.WriteLine("  2.  List Doctors");
        Console.WriteLine("  3.  Add Patient");
        Console.WriteLine("  4.  List Patients");
        Console.WriteLine("  5.  Edit Patient");
        Console.WriteLine("  6.  Delete Patient");
        Console.WriteLine("  -- LINQ Queries --");
        Console.WriteLine("  7.  Find Patient by Name");
        Console.WriteLine("  8.  Get Patients by Doctor");
        Console.WriteLine("  9.  Sort Doctors by Fee");
        Console.WriteLine("  10. Doctors with their Patients (Join)");
        Console.WriteLine("  11. Exit");
        Console.WriteLine("========================================");
        Console.Write("Select an option: ");
    }

    // ─── EF CORE CRUD ─────────────────────────────────────────────

    static void AddDoctorToDB()
    {
        Console.WriteLine("\n--- Add Doctor ---");
        Console.Write("Name: "); string name = Console.ReadLine()!;
        Console.Write("Specialization: "); string spec = Console.ReadLine()!;
        Console.Write("Consultation Fee: "); decimal fee = decimal.Parse(Console.ReadLine()!);

        try
        {
            _doctorService.AddDoctor(name, spec, fee);
            Console.WriteLine("\nDoctor saved to database!\n");
        }
        catch (Exception ex) { Logger.Log(ex); Console.WriteLine($"\nError: {ex.Message}\n"); }
    }

    static void ListDoctorsFromDB()
    {
        Console.WriteLine("\n--- Doctor List ---");
        var doctors = _doctorService.GetDoctors();
        if (!doctors.Any()) { Console.WriteLine("No doctors found.\n"); return; }

        Console.WriteLine($"{"ID",-5} {"Name",-20} {"Specialization",-20} {"Fee",-10}");
        Console.WriteLine(new string('-', 60));
        foreach (var d in doctors)
            Console.WriteLine($"{d.DoctorId,-5} {d.Name,-20} {d.Specialization,-20} Rs.{d.ConsultationFee:F2}");
        Console.WriteLine();
    }

    static void AddPatientToDB()
    {
        Console.WriteLine("\n--- Add Patient ---");
        Console.Write("Name: "); string name = Console.ReadLine()!;
        Console.Write("Age: "); int age = int.Parse(Console.ReadLine()!);
        Console.Write("Condition: "); string condition = Console.ReadLine()!;
        Console.Write("Appointment Date (yyyy-mm-dd): "); DateTime date = DateTime.Parse(Console.ReadLine()!);
        Console.Write("Doctor ID: "); int doctorId = int.Parse(Console.ReadLine()!);

        try
        {
            _patientService.AddPatient(name, age, condition, date, doctorId);
            Console.WriteLine("\nPatient saved to database!\n");
        }
        catch (Exception ex) { Logger.Log(ex); Console.WriteLine($"\nError: {ex.Message}\n"); }
    }

    static void ListPatientsFromDB()
    {
        Console.WriteLine("\n--- Patient List ---");
        var patients = _patientService.GetAllPatients();
        if (!patients.Any()) { Console.WriteLine("No patients found.\n"); return; }

        Console.WriteLine($"{"ID",-5} {"Name",-20} {"Age",-5} {"Condition",-20} {"Appt Date",-15} {"Doctor",-20}");
        Console.WriteLine(new string('-', 90));
        foreach (var p in patients)
        {
            string doctorName = p.Doctor != null ? p.Doctor.Name! : "N/A";
            Console.WriteLine($"{p.PatientId,-5} {p.Name,-20} {p.Age,-5} {p.Condition,-20} {p.AppointmentDate.ToShortDateString(),-15} {doctorName,-20}");
        }
        Console.WriteLine();
    }

    static void EditPatientInDB()
    {
        Console.WriteLine("\n--- Edit Patient ---");
        Console.Write("Patient ID: "); int id = int.Parse(Console.ReadLine()!);
        Console.Write("New Name: "); string name = Console.ReadLine()!;
        Console.Write("New Age: "); int age = int.Parse(Console.ReadLine()!);
        Console.Write("New Condition: "); string condition = Console.ReadLine()!;

        try
        {
            _patientService.EditPatient(id, name, age, condition);
            Console.WriteLine("\nPatient updated!\n");
        }
        catch (Exception ex) { Logger.Log(ex); Console.WriteLine($"\nError: {ex.Message}\n"); }
    }

    static void DeletePatientFromDB()
    {
        Console.WriteLine("\n--- Delete Patient ---");
        Console.Write("Patient ID: "); int id = int.Parse(Console.ReadLine()!);

        try
        {
            _patientService.DeletePatient(id);
            Console.WriteLine("\nPatient deleted!\n");
        }
        catch (Exception ex) { Logger.Log(ex); Console.WriteLine($"\nError: {ex.Message}\n"); }
    }

    // ─── LINQ QUERIES ──────────────────────────────────────────────

    static void FindPatientByName()
    {
        Console.WriteLine("\n--- Find Patient by Name ---");
        Console.Write("Enter name: "); string name = Console.ReadLine()!;

        try
        {
            var p = _patientService.FindPatientByName(name);
            if (p == null) { Console.WriteLine("Patient not found.\n"); return; }
            string doctorName = p.Doctor != null ? p.Doctor.Name! : "N/A";
            Console.WriteLine($"\nFound: ID={p.PatientId}, Name={p.Name}, Age={p.Age}");
            Console.WriteLine($"Condition={p.Condition}, Appointment={p.AppointmentDate.ToShortDateString()}, Doctor={doctorName}\n");
        }
        catch (Exception ex) { Logger.Log(ex); Console.WriteLine($"\nError: {ex.Message}\n"); }
    }

    static void GetPatientsByDoctor()
    {
        Console.WriteLine("\n--- Patients by Doctor ---");
        Console.Write("Enter Doctor ID: "); int doctorId = int.Parse(Console.ReadLine()!);

        try
        {
            var patients = _patientService.GetPatientsByDoctor(doctorId);
            if (!patients.Any()) { Console.WriteLine("No patients found for this doctor.\n"); return; }

            Console.WriteLine($"{"ID",-5} {"Name",-20} {"Age",-5} {"Condition",-20} {"Appt Date",-15}");
            Console.WriteLine(new string('-', 70));
            foreach (var p in patients)
                Console.WriteLine($"{p.PatientId,-5} {p.Name,-20} {p.Age,-5} {p.Condition,-20} {p.AppointmentDate.ToShortDateString(),-15}");
            Console.WriteLine();
        }
        catch (Exception ex) { Logger.Log(ex); Console.WriteLine($"\nError: {ex.Message}\n"); }
    }

    static void GetDoctorsSortedByFee()
    {
        Console.WriteLine("\n--- Doctors Sorted by Fee (Low to High) ---");

        try
        {
            var doctors = _doctorService.GetDoctorsSortedByFee();
            if (!doctors.Any()) { Console.WriteLine("No doctors found.\n"); return; }

            Console.WriteLine($"{"ID",-5} {"Name",-20} {"Specialization",-20} {"Fee",-10}");
            Console.WriteLine(new string('-', 60));
            foreach (var d in doctors)
                Console.WriteLine($"{d.DoctorId,-5} {d.Name,-20} {d.Specialization,-20} Rs.{d.ConsultationFee:F2}");
            Console.WriteLine();
        }
        catch (Exception ex) { Logger.Log(ex); Console.WriteLine($"\nError: {ex.Message}\n"); }
    }

    static void GetDoctorsWithPatients()
    {
        Console.WriteLine("\n--- Doctors with Their Patients ---");

        try
        {
            var doctors = _doctorService.GetDoctorsWithPatients();
            if (!doctors.Any()) { Console.WriteLine("No doctors found.\n"); return; }

            foreach (var d in doctors)
            {
                Console.WriteLine($"\nDoctor: [{d.DoctorId}] {d.Name} | {d.Specialization} | Rs.{d.ConsultationFee:F2}");
                if (d.Patients == null || !d.Patients.Any())
                    Console.WriteLine("   No patients assigned.");
                else
                    foreach (var p in d.Patients)
                        Console.WriteLine($"   -> [{p.PatientId}] {p.Name}, Age: {p.Age}, Condition: {p.Condition}");
            }
            Console.WriteLine();
        }
        catch (Exception ex) { Logger.Log(ex); Console.WriteLine($"\nError: {ex.Message}\n"); }
    }
}