using MediCare.Core.Entities;
using MediCare.Core.Enums;
using MediCare.Data.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Data.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        // Ensure Database schema is created
        await context.Database.EnsureCreatedAsync();

        // 1. Seed Roles
        string[] roles = [Roles.SuperAdmin, Roles.Admin, Roles.Doctor, Roles.Patient];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // 2. Seed Tenants (Clinics)
        if (!await context.Tenants.IgnoreQueryFilters().AnyAsync())
        {
            var tenants = new List<Tenant>
            {
                new Tenant
                {
                    Name = "Al-Amal Specialized Clinic",
                    Slug = "alamal",
                    Email = "contact@alamal-clinic.com",
                    Phone = "+20 100 123 4567",
                    Address = "25 El-Tahrir St, Dokki, Giza",
                    SubscriptionPlan = "Enterprise",
                    SubscriptionStatus = "Active",
                    SubscriptionExpiresAt = DateTime.UtcNow.AddMonths(12),
                    MaxDoctors = 50,
                    MaxAppointmentsPerMonth = 5000,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow.AddMonths(-3)
                },
                new Tenant
                {
                    Name = "Noor Family Health Center",
                    Slug = "noor",
                    Email = "info@noorhealth.com",
                    Phone = "+20 111 987 6543",
                    Address = "14 Abbas El-Akkad, Nasr City, Cairo",
                    SubscriptionPlan = "Professional",
                    SubscriptionStatus = "Active",
                    SubscriptionExpiresAt = DateTime.UtcNow.AddMonths(6),
                    MaxDoctors = 15,
                    MaxAppointmentsPerMonth = 1000,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow.AddMonths(-2)
                },
                new Tenant
                {
                    Name = "Pulse Dental & Care",
                    Slug = "pulse",
                    Email = "care@pulseclinic.com",
                    Phone = "+20 122 345 6789",
                    Address = "5 9th St, Maadi, Cairo",
                    SubscriptionPlan = "Starter",
                    SubscriptionStatus = "Active",
                    SubscriptionExpiresAt = DateTime.UtcNow.AddMonths(1),
                    MaxDoctors = 5,
                    MaxAppointmentsPerMonth = 250,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow.AddMonths(-1)
                }
            };

            await context.Tenants.AddRangeAsync(tenants);
            await context.SaveChangesAsync();
        }

        var alamalTenant = await context.Tenants.IgnoreQueryFilters().FirstAsync(t => t.Slug == "alamal");
        var noorTenant = await context.Tenants.IgnoreQueryFilters().FirstAsync(t => t.Slug == "noor");

        // 3. Seed SuperAdmin User (Global Scope, TenantId = null)
        var superAdminEmail = "superadmin@medicare.com";
        var superAdminUser = await userManager.FindByEmailAsync(superAdminEmail);
        if (superAdminUser == null)
        {
            superAdminUser = new ApplicationUser
            {
                UserName = superAdminEmail,
                Email = superAdminEmail,
                FullName = "Platform SuperAdmin",
                EmailConfirmed = true,
                TenantId = null,
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddMonths(-6)
            };

            var result = await userManager.CreateAsync(superAdminUser, "Admin@123456");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(superAdminUser, Roles.SuperAdmin);
            }
        }

        // 4. Seed Clinic Admins
        var alamalAdminEmail = "admin.alamal@medicare.com";
        if (await userManager.FindByEmailAsync(alamalAdminEmail) == null)
        {
            var alamalAdmin = new ApplicationUser
            {
                UserName = alamalAdminEmail,
                Email = alamalAdminEmail,
                FullName = "Dr. Karim Mansour (Al-Amal Admin)",
                EmailConfirmed = true,
                TenantId = alamalTenant.Id,
                IsActive = true
            };
            var res = await userManager.CreateAsync(alamalAdmin, "Admin@123456");
            if (res.Succeeded)
            {
                await userManager.AddToRoleAsync(alamalAdmin, Roles.Admin);
            }
        }

        var noorAdminEmail = "admin.noor@medicare.com";
        if (await userManager.FindByEmailAsync(noorAdminEmail) == null)
        {
            var noorAdmin = new ApplicationUser
            {
                UserName = noorAdminEmail,
                Email = noorAdminEmail,
                FullName = "Ms. Salma Adel (Noor Admin)",
                EmailConfirmed = true,
                TenantId = noorTenant.Id,
                IsActive = true
            };
            var res = await userManager.CreateAsync(noorAdmin, "Admin@123456");
            if (res.Succeeded)
            {
                await userManager.AddToRoleAsync(noorAdmin, Roles.Admin);
            }
        }

        // 5. Seed Specializations
        if (!await context.Specializations.AnyAsync())
        {
            var specializations = new List<Specialization>
            {
                new Specialization { Name = "Cardiology", Description = "Heart health and cardiovascular disorders", Icon = "bi-heart-pulse" },
                new Specialization { Name = "Dermatology", Description = "Skin, hair, and nail treatments", Icon = "bi-bandaid" },
                new Specialization { Name = "Pediatrics", Description = "Infant, child, and adolescent healthcare", Icon = "bi-emoji-smile" },
                new Specialization { Name = "Orthopedics", Description = "Bone, joint, and musculoskeletal care", Icon = "bi-activity" },
                new Specialization { Name = "Neurology", Description = "Brain and nervous system disorders", Icon = "bi-lightning-charge" },
                new Specialization { Name = "General Practice", Description = "Comprehensive primary medical care", Icon = "bi-hospital" },
                new Specialization { Name = "Ophthalmology", Description = "Eye vision examination and care", Icon = "bi-eye" },
                new Specialization { Name = "Dentistry", Description = "Oral healthcare and dental treatments", Icon = "bi-shield-plus" }
            };

            await context.Specializations.AddRangeAsync(specializations);
            await context.SaveChangesAsync();
        }

        var cardioSpec = await context.Specializations.FirstAsync(s => s.Name == "Cardiology");
        var pediaSpec = await context.Specializations.FirstAsync(s => s.Name == "Pediatrics");
        var orthoSpec = await context.Specializations.FirstAsync(s => s.Name == "Orthopedics");
        var dermaSpec = await context.Specializations.FirstAsync(s => s.Name == "Dermatology");

        // 6. Seed Doctors
        if (!await context.Doctors.IgnoreQueryFilters().AnyAsync())
        {
            // Doctor 1: Dr. Ahmed Mostafa (Cardiology, Al-Amal)
            var doc1User = new ApplicationUser
            {
                UserName = "ahmed.doctor@medicare.com",
                Email = "ahmed.doctor@medicare.com",
                FullName = "Dr. Ahmed Mostafa",
                EmailConfirmed = true,
                TenantId = alamalTenant.Id,
                IsActive = true
            };
            await userManager.CreateAsync(doc1User, "Doctor@123456");
            await userManager.AddToRoleAsync(doc1User, Roles.Doctor);

            var doc1 = new Doctor
            {
                ApplicationUserId = doc1User.Id,
                TenantId = alamalTenant.Id,
                SpecializationId = cardioSpec.Id,
                ConsultationFee = 350.00m,
                Bio = "Senior Consultant of Interventional Cardiology with over 15 years of experience treating cardiac arrhythmias, coronary diseases, and heart failure.",
                IsApproved = true,
                ExperienceYears = 15
            };
            await context.Doctors.AddAsync(doc1);

            // Doctor 2: Dr. Sarah Ibrahim (Pediatrics, Al-Amal)
            var doc2User = new ApplicationUser
            {
                UserName = "sarah.doctor@medicare.com",
                Email = "sarah.doctor@medicare.com",
                FullName = "Dr. Sarah Ibrahim",
                EmailConfirmed = true,
                TenantId = alamalTenant.Id,
                IsActive = true
            };
            await userManager.CreateAsync(doc2User, "Doctor@123456");
            await userManager.AddToRoleAsync(doc2User, Roles.Doctor);

            var doc2 = new Doctor
            {
                ApplicationUserId = doc2User.Id,
                TenantId = alamalTenant.Id,
                SpecializationId = pediaSpec.Id,
                ConsultationFee = 250.00m,
                Bio = "Pediatric specialist passionate about newborn developmental screening, pediatric nutrition, and immunizations.",
                IsApproved = true,
                ExperienceYears = 9
            };
            await context.Doctors.AddAsync(doc2);

            // Doctor 3: Dr. Omar Farouk (Orthopedics, Noor)
            var doc3User = new ApplicationUser
            {
                UserName = "omar.doctor@medicare.com",
                Email = "omar.doctor@medicare.com",
                FullName = "Dr. Omar Farouk",
                EmailConfirmed = true,
                TenantId = noorTenant.Id,
                IsActive = true
            };
            await userManager.CreateAsync(doc3User, "Doctor@123456");
            await userManager.AddToRoleAsync(doc3User, Roles.Doctor);

            var doc3 = new Doctor
            {
                ApplicationUserId = doc3User.Id,
                TenantId = noorTenant.Id,
                SpecializationId = orthoSpec.Id,
                ConsultationFee = 300.00m,
                Bio = "Orthopedic surgeon specializing in sports injuries, knee arthroscopy, and spine rehabilitation.",
                IsApproved = true,
                ExperienceYears = 12
            };
            await context.Doctors.AddAsync(doc3);

            // Doctor 4: Dr. Mona Hassan (Dermatology, Noor)
            var doc4User = new ApplicationUser
            {
                UserName = "mona.doctor@medicare.com",
                Email = "mona.doctor@medicare.com",
                FullName = "Dr. Mona Hassan",
                EmailConfirmed = true,
                TenantId = noorTenant.Id,
                IsActive = true
            };
            await userManager.CreateAsync(doc4User, "Doctor@123456");
            await userManager.AddToRoleAsync(doc4User, Roles.Doctor);

            var doc4 = new Doctor
            {
                ApplicationUserId = doc4User.Id,
                TenantId = noorTenant.Id,
                SpecializationId = dermaSpec.Id,
                ConsultationFee = 280.00m,
                Bio = "Consultant dermatologist and laser specialist with international credentials in aesthetic and clinical dermatology.",
                IsApproved = true,
                ExperienceYears = 10
            };
            await context.Doctors.AddAsync(doc4);

            await context.SaveChangesAsync();

            // 7. Seed Schedules for doctors (Sunday through Thursday, 9am - 3pm)
            var days = new[] { DayOfWeek.Sunday, DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday };
            var allDocs = new[] { doc1, doc2, doc3, doc4 };

            foreach (var doc in allDocs)
            {
                foreach (var day in days)
                {
                    context.DoctorSchedules.Add(new DoctorSchedule
                    {
                        DoctorId = doc.Id,
                        TenantId = doc.TenantId,
                        DayOfWeek = day,
                        StartTime = new TimeSpan(9, 0, 0),
                        EndTime = new TimeSpan(15, 0, 0),
                        SlotDurationMinutes = 30,
                        IsActive = true
                    });
                }
            }
            await context.SaveChangesAsync();
        }

        // 8. Seed Patients
        if (!await context.Patients.IgnoreQueryFilters().AnyAsync())
        {
            var p1User = new ApplicationUser
            {
                UserName = "tarek.patient@medicare.com",
                Email = "tarek.patient@medicare.com",
                FullName = "Tarek Mahmoud",
                PhoneNumber = "+20 101 234 5678",
                EmailConfirmed = true,
                TenantId = alamalTenant.Id,
                IsActive = true
            };
            await userManager.CreateAsync(p1User, "Patient@123456");
            await userManager.AddToRoleAsync(p1User, Roles.Patient);

            var p1 = new Patient
            {
                ApplicationUserId = p1User.Id,
                TenantId = alamalTenant.Id,
                BloodGroup = "O+",
                EmergencyContact = "Brother: +20 109 876 5432",
                Allergies = "Penicillin",
                MedicalHistory = "Mild hypertension diagnosed 2023"
            };
            await context.Patients.AddAsync(p1);

            var p2User = new ApplicationUser
            {
                UserName = "hoda.patient@medicare.com",
                Email = "hoda.patient@medicare.com",
                FullName = "Hoda Ali",
                PhoneNumber = "+20 114 567 8901",
                EmailConfirmed = true,
                TenantId = alamalTenant.Id,
                IsActive = true
            };
            await userManager.CreateAsync(p2User, "Patient@123456");
            await userManager.AddToRoleAsync(p2User, Roles.Patient);

            var p2 = new Patient
            {
                ApplicationUserId = p2User.Id,
                TenantId = alamalTenant.Id,
                BloodGroup = "A+",
                EmergencyContact = "Husband: +20 115 678 9012",
                Allergies = "None",
                MedicalHistory = "Seasonal allergic rhinitis"
            };
            await context.Patients.AddAsync(p2);

            var p3User = new ApplicationUser
            {
                UserName = "khaled.patient@medicare.com",
                Email = "khaled.patient@medicare.com",
                FullName = "Khaled Salem",
                PhoneNumber = "+20 128 765 4321",
                EmailConfirmed = true,
                TenantId = noorTenant.Id,
                IsActive = true
            };
            await userManager.CreateAsync(p3User, "Patient@123456");
            await userManager.AddToRoleAsync(p3User, Roles.Patient);

            var p3 = new Patient
            {
                ApplicationUserId = p3User.Id,
                TenantId = noorTenant.Id,
                BloodGroup = "B+",
                EmergencyContact = "Father: +20 120 123 4567",
                Allergies = "Sulfa drugs",
                MedicalHistory = "Knee strain from sports activities"
            };
            await context.Patients.AddAsync(p3);

            await context.SaveChangesAsync();

            // 9. Seed Appointments & Medical Records & Prescriptions
            var doc1 = await context.Doctors.IgnoreQueryFilters().FirstAsync(d => d.SpecializationId == cardioSpec.Id);
            var doc3 = await context.Doctors.IgnoreQueryFilters().FirstAsync(d => d.SpecializationId == orthoSpec.Id);

            // Completed appointment with full medical record and prescription
            var aptPast = new Appointment
            {
                DoctorId = doc1.Id,
                PatientId = p1.Id,
                TenantId = alamalTenant.Id,
                AppointmentDateTime = DateTime.Today.AddDays(-3).AddHours(10),
                Status = AppointmentStatus.Completed,
                Fee = doc1.ConsultationFee,
                Notes = "Routine cardiac checkup and blood pressure monitoring.",
                CreatedAt = DateTime.UtcNow.AddDays(-7)
            };
            await context.Appointments.AddAsync(aptPast);
            await context.SaveChangesAsync();

            var medRecord = new MedicalRecord
            {
                AppointmentId = aptPast.Id,
                DoctorId = doc1.Id,
                PatientId = p1.Id,
                TenantId = alamalTenant.Id,
                Symptoms = "Intermittent mild chest tightness on strenuous climbing, blood pressure 135/85.",
                Diagnosis = "Stage 1 Essential Hypertension with sinus rhythm.",
                TreatmentNotes = "Prescribed daily antihypertensive medication. Recommended 30 mins aerobic walking daily and sodium restriction.",
                CreatedAt = aptPast.AppointmentDateTime.AddMinutes(40)
            };
            await context.MedicalRecords.AddAsync(medRecord);
            await context.SaveChangesAsync();

            var rx = new Prescription
            {
                MedicalRecordId = medRecord.Id,
                DoctorId = doc1.Id,
                PatientId = p1.Id,
                TenantId = alamalTenant.Id,
                PrescriptionDate = aptPast.AppointmentDateTime,
                Instructions = "Take medications on time with full glass of water. Return for follow-up in 4 weeks."
            };
            await context.Prescriptions.AddAsync(rx);
            await context.SaveChangesAsync();

            var rxItems = new List<PrescriptionItem>
            {
                new PrescriptionItem
                {
                    PrescriptionId = rx.Id,
                    MedicineName = "Concor (Bisoprolol) 5mg",
                    Dosage = "1 tablet",
                    Frequency = "Once daily morning after breakfast",
                    DurationDays = 30
                },
                new PrescriptionItem
                {
                    PrescriptionId = rx.Id,
                    MedicineName = "Omega-3 Cardio 1000mg",
                    Dosage = "1 capsule",
                    Frequency = "Once daily after lunch",
                    DurationDays = 30
                }
            };
            await context.PrescriptionItems.AddRangeAsync(rxItems);

            // Today's Confirmed Appointment
            var aptToday = new Appointment
            {
                DoctorId = doc1.Id,
                PatientId = p2.Id,
                TenantId = alamalTenant.Id,
                AppointmentDateTime = DateTime.Today.AddHours(11).AddMinutes(30),
                Status = AppointmentStatus.Confirmed,
                Fee = doc1.ConsultationFee,
                Notes = "Follow up ECG and lipid profile review.",
                CreatedAt = DateTime.UtcNow.AddDays(-2)
            };
            await context.Appointments.AddAsync(aptToday);

            // Tomorrow's Pending Appointment
            var aptTomorrow = new Appointment
            {
                DoctorId = doc3.Id,
                PatientId = p3.Id,
                TenantId = noorTenant.Id,
                AppointmentDateTime = DateTime.Today.AddDays(1).AddHours(10),
                Status = AppointmentStatus.Pending,
                Fee = doc3.ConsultationFee,
                Notes = "Right knee pain after soccer match.",
                CreatedAt = DateTime.UtcNow.AddHours(-5)
            };
            await context.Appointments.AddAsync(aptTomorrow);

            await context.SaveChangesAsync();
        }
    }
}
