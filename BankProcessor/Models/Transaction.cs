using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankProcessor.Models
{
   public class Transaction
   {
      public string BankCode { get; set; } = string.Empty;
      public string Account { get; set; } = string.Empty;
      public decimal Amount { get; set; }
      //TO-DO: Cambiar a enumeración el tipo de transacción
      public TransactionType TransactionType { get; set; } = TransactionType.None;
      public DateTime Timestamp { get; set; }
      public TransactionState State { get; set; } = TransactionState.Rejected;
   }
}
