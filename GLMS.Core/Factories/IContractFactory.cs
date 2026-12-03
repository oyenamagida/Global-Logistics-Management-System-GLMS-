using GLMS.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GLMS.Core.Factories
{
    public interface IContractFactory
    {

        Contract CreateContract(int clientId, DateTime startDate,
           DateTime endDate, string serviceLevel);

    }
}
