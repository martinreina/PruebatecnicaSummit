using BankProcessor.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BankProcessor
{
   public class CsvTransactionParser : ITransactionParser
   {
    /// <summary>
    /// Carga las transacciones del archivo.
    /// </summary>
    /// <param name="fileStream">Archivo a cargar</param>
    /// <returns>Lista de transacciones</returns>
      public IEnumerable<Transaction> Parse(Stream fileStream)
      {
         List<Transaction> result = new List<Transaction>();
         using (var reader = new StreamReader(fileStream))
         {
            List<string> listA = new List<string>();
            List<string> listB = new List<string>();
            while (!reader.EndOfStream)
            {
               reader.ReadLine();
               String line = reader.ReadLine();
               if (line != null)
               {
                  var values = line.Split(',');
                  Transaction trx = new Transaction();
                  trx.BankCode = values[0];
                  trx.Account = values[1];
                  trx.Amount = decimal.Parse(values[2], CultureInfo.InvariantCulture); ;
                  TransactionType type = TransactionType.None;
                  Enum.TryParse(values[3], out type);
                  trx.TransactionType = type;
                  trx.Timestamp = DateTime.Parse(values[4]);
                  trx.State = trx.State = getState(trx.BankCode, trx.Account, trx.TransactionType, trx.Amount);
                  result.Add(trx);
               }
            }
         }
         return result;
      }

      /// <summary>
      /// Obtiene el estado de la transacción
      /// </summary>
      /// <param name="bankCode">Código del banco</param>
      /// <param name="account">Cuenta del movimiento</param>
      /// <param name="type">Tipo de transacción</param>
      /// <param name="amount">Valor de la transacción</param>
      /// <returns>Estado de la transacción</returns>

      TransactionState getState(String bankCode, String account, TransactionType type, decimal amount)
      {
         TransactionState state = TransactionState.Rejected;
         Banks.Bank = bankCode;
         if ((type == TransactionType.Withdrawal && amount > 0) || (type == TransactionType.Deposit && amount < 0))
         {
            return state;
         }
         if (Regex.IsMatch(account, @"^\d+$") && Banks.isValidBank())
         {
            state = TransactionState.Accepted;
         }

         return state;
      }
   }

}
