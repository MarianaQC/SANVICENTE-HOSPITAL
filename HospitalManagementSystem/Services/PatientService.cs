using System;
using System.Collections.Generic;
using System.Linq;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Services;

public class PatientService
{
     private readonly AppDbContext _context;

        public PatientService(AppDbContext context)
        {
            _context = context;
        }

        // Add a new patient to the database
        public bool AddPatient(Patient newPatient)
        {
            try
            {
                // Check if a patient with the same document already exists
                bool exists = _context.Patients.Any(p => p.Document == newPatient.Document);
                if (exists)
                {
                    Console.WriteLine("  ❌ A patient with this document already exists.");
                    return false;
                }

                _context.Patients.Add(newPatient);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ❌ Error adding patient: {ex.Message}");
                return false;
            }
        }

        // Update an existing patient's information
        public bool UpdatePatient(Patient updatedPatient)
        {
            try
            {
                Patient current = _context.Patients.Find(updatedPatient.Id);
                if (current == null)
                {
                    Console.WriteLine("  ❌ Patient not found.");
                    return false;
                }

                // Check if another patient already uses the new document
                bool documentUsed = _context.Patients
                    .Any(p => p.Document == updatedPatient.Document && p.Id != updatedPatient.Id);
                if (documentUsed)
                {
                    Console.WriteLine("  ❌ Another patient already has this document.");
                    return false;
                }

                current.Name = updatedPatient.Name;
                current.Document = updatedPatient.Document;
                current.Age = updatedPatient.Age;
                current.Phone = updatedPatient.Phone;
                current.Email = updatedPatient.Email;

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error updating patient: {ex.Message}");
                return false;
            }
        }

        // Return all patients ordered by name
        public List<Patient> GetAllPatients()
        {
            return _context.Patients.OrderBy(p => p.Name).ToList();
        }

        // Find a single patient by document
        public Patient GetPatientByDocument(string document)
        {
            return _context.Patients.FirstOrDefault(p => p.Document == document);
        }

        // Find a single patient by ID
        public Patient GetPatientById(int id)
        {
            return _context.Patients.Find(id);
        }
}