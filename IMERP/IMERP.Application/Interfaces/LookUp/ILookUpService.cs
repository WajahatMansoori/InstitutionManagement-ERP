using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMERP.Application.Interfaces.LookUp
{
    public interface ILookUpService
    {
        Task SeedCountriesAsync();
        Task SeedCitiesAsync();
    }
}
