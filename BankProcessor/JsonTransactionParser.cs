using BankProcessor.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BankProcessor
{
   public class JsonTransactionParser : ITransactionParser
   {
      /// <summary>
      /// Carga las transacciones del archivo.
      /// </summary>
      /// <param name="fileStream">Archivo a cargar</param>
      /// <returns>Lista de transacciones</returns>
      public IEnumerable<Transaction> Parse(Stream fileStream)
      {
         List<Transaction> result = JsonConvert.DeserializeObject<List<Transaction>>(new StreamReader(fileStream).ReadToEnd());
         foreach (Transaction trx in result)
         {
            trx.State = getState(trx.BankCode, trx.Account, trx.TransactionType, trx.Amount);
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
