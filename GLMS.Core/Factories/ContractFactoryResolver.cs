using System;
using System.Collections.Generic;
using System.Text;

namespace GLMS.Core.Factories
{
    public class ContractFactoryResolver
    {

        public static IContractFactory Resolve(string serviceLevel)
        {
            return serviceLevel.ToLower() switch
            {
                "premium" => new PremiumContractFactory(),
                "enterprise" => new EnterpriseContractFactory(),
                _ => new StandardContractFactory()
            };

        }
    }
}