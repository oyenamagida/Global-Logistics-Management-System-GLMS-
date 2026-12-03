using System;
using System.Collections.Generic;
using System.Text;

namespace GLMS.Core.Models
{
    public class Contract
    {

        public int ContractId { get; set; }
        public int ClientId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ContractStatus Status { get; set; } = ContractStatus.Draft;
        public string ServiceLevel { get; set; } = string.Empty;

        // File handling
        public string? SignedAgreementPath { get; set; }
        public string? SignedAgreementFileName { get; set; }

        // Navigation
        public Client Client { get; set; } = null!;
        public ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();

    }
}
