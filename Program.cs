using System;
using System.Collections.Generic;
using System.Linq;
public interface IPerson
{
    void DisplayDetails();
}
public abstract class Person : IPerson
{
    private readonly string _id; 
    private string _name;
    public string Id { get { return _id; } }
    public string Name
    {
        get { return _name; }
        set
        {
            if (ValidationHelper.IsNameValid(value))
            {
                _name = value;
            }
            else
            {
                Console.WriteLine("Error: Name cannot be empty.");
            }
        }
    }
    protected Person(string id, string name)
    {
        if (!ValidationHelper.IsIdValid(id))
        {
            throw new ArgumentException("Invalid ID format.");
        }
        _id = id;
        Name = name;
    }
    public abstract void DisplayDetails();
}
public class Patient : Person
{
    public delegate void CriticalConditionHandler(Patient patient);
    public event CriticalConditionHandler OnCriticalCondition;
    private int _stressLevel;
    public string MedicalHistory { get; set; }

    public int StressLevel
    {
        get { return _stressLevel; }
        set
        {
            _stressLevel = value;
            if (_stressLevel > 8)
            {
                OnCriticalCondition?.Invoke(this);
            }
        }
    }
    public static int TotalPatients { get; private set; }
    public Patient(string id, string name, string medicalHistory) : base(id, name)
    {
        MedicalHistory = medicalHistory;
        TotalPatients++;
    }
    public override void DisplayDetails()
    {
        Console.WriteLine($"--- Patient ---");
        Console.WriteLine($"ID: {Id}, Name: {Name}");
        Console.WriteLine($"Medical History: {MedicalHistory}");
        Console.WriteLine($"Current Stress Level: {StressLevel}/10");
        Console.WriteLine("---------------");
    }
}
public class Therapist : Person
{
    public string Specialization { get; set; }

    public Therapist(string id, string name, string specialization) : base(id, name)
    {
        Specialization = specialization;
    }
    public override void DisplayDetails()
    {
        Console.WriteLine($"--- Therapist ---");
        Console.WriteLine($"ID: {Id}, Name: {Name}");
        Console.WriteLine($"Specialization: {Specialization}");
        Console.WriteLine("-----------------");
    }
}
public class AdminStaff : Person
{
    public string Role { get; set; }

    public AdminStaff(string id, string name, string role) : base(id, name)
    {
        Role = role;
    }
    public override void DisplayDetails()
    {
        Console.WriteLine($"--- Admin Staff ---");
        Console.WriteLine($"ID: {Id}, Name: {Name}");
        Console.WriteLine($"Role: {Role}");
        Console.WriteLine("-------------------");
    }
}
public static class ValidationHelper
{
    public static bool IsNameValid(string name)
    {
        return !string.IsNullOrWhiteSpace(name);
    }

    public static bool IsIdValid(string id)
    {
        return !string.IsNullOrWhiteSpace(id) && id.Length == 5 && char.IsLetter(id[0]);
    }
}
public class Clinic
{
    private List<Person> _people = new List<Person>();

    public void RegisterPerson(Person person)
    {
        _people.Add(person);
        Console.WriteLine($"Registered: {person.Name}");
    }

    public void DisplayAllPeople()
    {
        Console.WriteLine("\n=== All People in the Clinic ===");
        foreach (var person in _people)
        {
            person.DisplayDetails();
        }
        Console.WriteLine("================================");
    }
}
public class Program
{
    public static void Main(string[] args)
    { Console.WriteLine("--- Welcome to the Psychological Safety Center System ---");
        var patient1 = new Patient("P1234", "Ahmad Saleh", "Anxiety Disorder");
        var therapist1 = new Therapist("T5678", "Dr. Fatima Ali", "Cognitive Behavioral Therapy");
        var admin1 = new AdminStaff("A9012", "Layla Youssef", "Receptionist"); 

        patient1.OnCriticalCondition += PatientInDistress;
        var clinic = new Clinic();
        clinic.RegisterPerson(patient1);
        clinic.RegisterPerson(therapist1);
        clinic.RegisterPerson(admin1);
        clinic.DisplayAllPeople();
        Console.WriteLine("\nUpdating patient's stress level...");

        patient1.StressLevel = 5;
        Console.WriteLine($"Stress level for {patient1.Name} is now {patient1.StressLevel}. No event fired.");

        patient1.StressLevel = 9;
        Console.WriteLine($"Stress level for {patient1.Name} is now {patient1.StressLevel}. Event should be fired.");
        Console.WriteLine($"\nTotal number of registered patients: {Patient.TotalPatients}");
        Console.WriteLine("\n--- System Test Complete ---");
    }
    public static void PatientInDistress(Patient patient)
    {
        Console.WriteLine($"\n!!! ALERT !!!");
        Console.WriteLine($"Patient {patient.Name} (ID: {patient.Id}) is in critical condition!");
        Console.WriteLine($"Stress level has reached {patient.StressLevel}. Immediate action required.");
        Console.WriteLine($"!!!!!!!!!!!!!\n");
    }
}
