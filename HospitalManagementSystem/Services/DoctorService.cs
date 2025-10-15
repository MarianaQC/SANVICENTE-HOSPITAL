using System;
using System.Collections.Generic;
using System.Linq;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Services
{
    public class DoctorService
    {
        private readonly AppDbContext _context;

        public DoctorService(AppDbContext context)
        {
            _context = context;
        }

        // Add a new doctor to the database
        public bool AddDoctor(Doctor newDoctor)
        {
            try
            {
                bool exists = _context.Doctors.Any(d => d.Document == newDoctor.Document);
                if (exists)
                {
                    Console.WriteLine("  ❌ A doctor with this document already exists.");
                    return false;
                }

                _context.Doctors.Add(newDoctor);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ❌ Error adding doctor: {ex.Message}");
                return false;
            }
        }

        // Update an existing doctor's information
        public bool UpdateDoctor(Doctor updatedDoctor)
        {
            try
            {
                Doctor current = _context.Doctors.Find(updatedDoctor.Id);
                if (current == null)
                {
                    Console.WriteLine("  ❌ Doctor not found.");
                    return false;
                }

                bool documentUsed = _context.Doctors
                    .Any(d => d.Document == updatedDoctor.Document && d.Id != updatedDoctor.Id);
                if (documentUsed)
                {
                    Console.WriteLine("  ❌ Another doctor already has this document.");
                    return false;
                }

                current.Name = updatedDoctor.Name;
                current.Document = updatedDoctor.Document;
                current.Specialty = updatedDoctor.Specialty;
                current.Phone = updatedDoctor.Phone;
                current.Email = updatedDoctor.Email;

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ❌ Error updating doctor: {ex.Message}");
                return false;
            }
        }

        // Return all doctors ordered by name
        public List<Doctor> GetAllDoctors()
        {
            return _context.Doctors.OrderBy(d => d.Name).ToList();
        }

        // Return doctors filtered by specialty
        public List<Doctor> GetDoctorsBySpecialty(string specialty)
        {
            return _context.Doctors
                .Where(d => d.Specialty.ToLower() == specialty.ToLower())
                .OrderBy(d => d.Name)
                .ToList();
        }

        // Find a single doctor by ID
        public Doctor GetDoctorById(int id)
        {
            return _context.Doctors.Find(id);
        }
    }
}