using IMERP.Application.Interfaces.InstituteSetup;
using IMERP.Application.Interfaces.LookUp;
using Microsoft.EntityFrameworkCore;
using Shared.Data;
using Shared.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMERP.Application.Services.InstituteSetup
{
    public class StartupSeederService: IStartupSeederService
    {
        private readonly AppDbContext _context;
        private readonly ILookUpService _lookUpService;

        public StartupSeederService(
        AppDbContext context,
        ILookUpService lookUpService)
        {
            _context = context;
            _lookUpService = lookUpService;
        }

        public async Task SeedAsync()
        {
            // Countries
            if (!await _context.Countries.AnyAsync())
            {
                await _lookUpService.SeedCountriesAsync();
            }

            // Cities
            if (!await _context.Cities.AnyAsync())
            {
                await _lookUpService.SeedCitiesAsync();
            }

            // Gender
            if (!await _context.Genders.AnyAsync())
            {
                await _context.Genders.AddRangeAsync(
                    new Gender { GenderName = "Male" },
                    new Gender { GenderName = "Female" },
                    new Gender { GenderName = "Prefer Not To Disclose" }
                );
            }

            // Marital Status
            if (!await _context.MaritalStatuses.AnyAsync())
            {
                await _context.MaritalStatuses.AddRangeAsync(
                    new MaritalStatus { MaritalStatusName = "Single" },
                    new MaritalStatus { MaritalStatusName = "Married" },
                    new MaritalStatus { MaritalStatusName = "Divorced" },
                    new MaritalStatus { MaritalStatusName = "Widowed" }
                );
            }

            // Blood Groups
            if (!await _context.BloodGroups.AnyAsync())
            {
                await _context.BloodGroups.AddRangeAsync(
                    new BloodGroup { BloodGroupName = "A+" },
                    new BloodGroup { BloodGroupName = "A-" },
                    new BloodGroup { BloodGroupName = "B+" },
                    new BloodGroup { BloodGroupName = "B-" },
                    new BloodGroup { BloodGroupName = "AB+" },
                    new BloodGroup { BloodGroupName = "AB-" },
                    new BloodGroup { BloodGroupName = "O+" },
                    new BloodGroup { BloodGroupName = "O-" }
                );
            }

            // Religion
            if (!await _context.Religions.AnyAsync())
            {
                await _context.Religions.AddRangeAsync(
                    new Religion { ReligionName = "Islam" },
                    new Religion { ReligionName = "Christianity" },
                    new Religion { ReligionName = "Hinduism" },
                    new Religion { ReligionName = "Sikhism" },
                    new Religion { ReligionName = "Buddhism" },
                    new Religion { ReligionName = "Judaism" },
                    new Religion { ReligionName = "Other" }
                );
            }

            // Payment Methods
            if (!await _context.PaymentMethods.AnyAsync())
            {
                await _context.PaymentMethods.AddRangeAsync(
                    new PaymentMethod { PaymentMethodName = "JazzCash" },
                    new PaymentMethod { PaymentMethodName = "EasyPaisa" }
                );
            }

            // Access Roles
            if (!await _context.AccessRoles.AnyAsync())
            {
                await _context.AccessRoles.AddRangeAsync(
                    new AccessRole { AccessRoleName = "Super Admin" },
                    new AccessRole { AccessRoleName = "Admin" },
                    new AccessRole { AccessRoleName = "Branch Admin" },
                    new AccessRole { AccessRoleName = "HR Admin" },
                    new AccessRole { AccessRoleName = "Finance" },
                    new AccessRole { AccessRoleName = "Student" },
                    new AccessRole { AccessRoleName = "Teacher" },
                    new AccessRole { AccessRoleName = "Parent" }
                );
            }

            await _context.SaveChangesAsync();
        }
    }
}
