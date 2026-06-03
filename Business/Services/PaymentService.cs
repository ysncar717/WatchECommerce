using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Abstracts.IServices;

namespace Business.Services
{
    public class PaymentService : IPaymentService
    {
        public async Task<bool> ProcessPaymentAsync(string cardNumber, string expireMonth, string expireYear, string cvv, decimal totalAmount)
        {
            await Task.Delay(1000);

            if (string.IsNullOrEmpty(cardNumber)) return false;

            string clearedCardNumber = new string(cardNumber.Where(char.IsDigit).ToArray());

            if (clearedCardNumber.Length == 16 && cvv.Length == 3)
            {
                return true;
            }
           
            return false;
        }
    }
}
