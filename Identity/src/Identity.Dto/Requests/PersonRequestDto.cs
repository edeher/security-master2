using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Dto.Requests
{
    public class PersonRequestDto
    {
        public string Email { get; set; } = default!;
        public string FullName { get; set; } = default!;
        public bool Status { get; set; } = true;
    }
}
