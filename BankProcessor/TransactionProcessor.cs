using BankProcessor.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankProcessor
{
   public class TransactionProcessor
   {

      /// <summary>
      /// Agrega las transacciones al informe
      /// </summary>
      /// <param name="transactions">Listado de transacciones</param>
      /// <returns>Insumo para el informe</returns>
      public IDictionary<String, BankTransactionSummary> Process(IEnumerable<Transaction> transactions)
      {
         var summary = new Dictionary<String, BankTransactionSummary>();

         foreach (var transaction in transactions)
         {
            //Validar transacción, si no pasa validación no se agrega al reporte
            //Se agrega al reporte de rechazos
            BankTransactionSummary bankSummary;
            if (!summary.TryGetValue(transaction.BankCode + "-" + transaction.State, out bankSummary))
            {
               bankSummary = new BankTransactionSummary();
               summary[transaction.BankCode + "-" + transaction.State] = bankSummary;
            }
            bankSummary.Add(transaction);
         }

         return summary;
      }
   }
}
