using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Abstracts.IServices
{
    public interface IPaymentService
    {
        Task<bool> ProcessPaymentAsync(string cardNumber, string expireMonth, string expireYear, string cvv, decimal totalAmount);
    }
}

