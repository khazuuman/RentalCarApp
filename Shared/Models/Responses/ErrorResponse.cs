using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Models.Responses
{
    public class ErrorResponse
    {
        public int ErrorCode { get; set; }
        public string? Message { get; set; }
    }
}
