using BankProcessor.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankProcessor
{
   public static class Banks
   {
      public static String Bank = "";
      public static List<String> List;
      public static IDictionary<String, BankTransactionSummary> Data;

      /// <summary>
      /// Evalua si el banco de la transacción es permitido
      /// </summary>
      /// <returns>Verdadero o Falso según el caso</returns>
      public static bool isValidBank()
      {
         if (String.IsNullOrWhiteSpace(Bank)) return false;
         return List.Contains(Bank);
      }

      /// <summary>
      /// Muestra el reporte en la consola
      /// </summary>

      public static void showReport()
      {
         if (Data != null)
         {
            foreach (String key in List)
            {
               Console.WriteLine($"-----> {key} <------");
               Console.WriteLine($"Aceptadas");
               Console.WriteLine($"Depositos: {Data[key + "-" + TransactionState.Accepted].DepositCount}, Total: {Data[key + "-" + TransactionState.Accepted].DepositTotal}.");
               Console.WriteLine($"Retiros: {Data[key + "-" + TransactionState.Accepted].WithdrawalCount}, Total: {Data[key + "-" + TransactionState.Accepted].WithdrawalTotal * -1}");
               Console.WriteLine("\nRechazadas");
               Console.WriteLine($"Depositos: {Data[key + "-" + TransactionState.Rejected].DepositCount}, Total: {Data[key + "-" + TransactionState.Rejected].DepositTotal}.");
               Console.WriteLine($"Retiros: {Data[key + "-" + TransactionState.Rejected].WithdrawalCount}, Total: {Data[key + "-" + TransactionState.Rejected].WithdrawalTotal * -1}");
               
               Console.WriteLine("--------------------------\n");
            }
         }
      }
   }
}
