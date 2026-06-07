using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMERP.Application.Interfaces.InstituteSetup
{
    public interface IStartupSeederService
    {
        Task SeedAsync();
    }
}
