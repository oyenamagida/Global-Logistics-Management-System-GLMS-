using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace GLMS.Core.Models
{
    public class Client
    {

        public int ClientId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;

        public string? UserId { get; set; }

        public ICollection<Contract> Contracts { get; set; } = new List<Contract>();

    }
}
