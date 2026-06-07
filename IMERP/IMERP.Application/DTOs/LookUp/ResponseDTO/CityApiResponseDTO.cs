using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMERP.Application.DTOs.LookUp.ResponseDTO
{
    public class CityApiResponseDTO
    {
        public bool error { get; set; }
        public List<string> data { get; set; }
    }
}
