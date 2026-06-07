using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMERP.Application.DTOs.LookUp.ResponseDTO
{
    public class CountryResponseDTO
    {
        public Name name { get; set; }
    }
    public class Name
    {
        public string common { get; set; }
    }
}
