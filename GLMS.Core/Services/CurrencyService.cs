using System;
using System.Collections.Generic;
using System.Text;

namespace GLMS.Core.Services
{
    public class CurrencyService
    {

        public decimal ConvertUsdToZar(decimal usdAmount, decimal exchangeRate)
        {
            if (exchangeRate <= 0)
                throw new ArgumentException("Exchange rate must be greater than zero.");

            if (usdAmount < 0)
                throw new ArgumentException("USD amount cannot be negative.");

            return usdAmount * exchangeRate;
        }
    }

}

