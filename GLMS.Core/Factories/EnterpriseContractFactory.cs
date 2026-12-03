using GLMS.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GLMS.Core.Factories
{
    public class EnterpriseContractFactory : IContractFactory
    {
        public Contract CreateContract(int clientId, DateTime startDate,
            DateTime endDate, string serviceLevel)
        {
            // Enterprise contracts get a minimum of 12 months
            var adjustedEndDate = endDate < startDate.AddMonths(12)
                ? startDate.AddMonths(12)
                : endDate;

            return new Contract
            {
                ClientId = clientId,
                StartDate = startDate,
                EndDate = adjustedEndDate,
                ServiceLevel = "Enterprise",
                Status = ContractStatus.Draft
            };
        }
    }
}
