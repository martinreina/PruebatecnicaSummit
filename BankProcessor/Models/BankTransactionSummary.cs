using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace BankProcessor.Models
{
   public class BankTransactionSummary
   {
      public int DepositCount { get; private set; }
      public decimal DepositTotal { get; private set; }
      public int WithdrawalCount { get; private set; }
      public decimal WithdrawalTotal { get; private set; }
      /// <summary>
      /// Agrega la transacción al resumen del informe
      /// </summary>
      /// <param name="transaction"></param>
      public void Add(Transaction transaction)
      {
         //Agregar transacción para el reporte
         switch (transaction.TransactionType)
         {
            case TransactionType.None:
               break;
            case TransactionType.Deposit:
               DepositCount++;
               DepositTotal += transaction.Amount;
               break;
            case TransactionType.Withdrawal:
               WithdrawalCount++;
               WithdrawalTotal += transaction.Amount;
               break;
         }
      }
   }
}
