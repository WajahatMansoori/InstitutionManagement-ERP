using IMERP.Application.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMERP.Application.DTOs.Wrapper
{
    public class DataWrapper<T>
    {
        public bool success { get; set; }
        public T? data { get; set; }
        public string message { get; set; }
        public ResponseCode code { get; set; }
    }
}
