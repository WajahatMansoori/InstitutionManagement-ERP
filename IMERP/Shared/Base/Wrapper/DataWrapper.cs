using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Shared.Base.Wrapper
{
    public class DataWrapper<T>
    {
        public bool Success { get; set; }
        public T? Data { get; set; }
        public string Message { get; set; }
        public string Code { get; set; }
        //public ResponseCode code { get; set; }

        public DataWrapper(bool success, string code, string message, T data)
        {
            Success = success;
            Code = code;
            Message = message;
            Data = data;
        }
    }


}
