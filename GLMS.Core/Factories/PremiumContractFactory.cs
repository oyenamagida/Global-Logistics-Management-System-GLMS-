using GLMS.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GLMS.Core.Factories
{
    public class PremiumContractFactory : IContractFactory
    {
        public Contract CreateContract(int clientId, DateTime startDate,
            DateTime endDate, string serviceLevel)
        {
            // Premium contracts get a minimum of 6 months
            var adjustedEndDate = endDate < startDate.AddMonths(6)
                ? startDate.AddMonths(6)
                : endDate;

            return new Contract
            {
                ClientId = clientId,
                StartDate = startDate,
                EndDate = adjustedEndDate,
                ServiceLevel = "Premium",
                Status = ContractStatus.Draft
            };
        }
    }
}
