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
		public IDictionary<string, BankTransactionSummary> Process(IEnumerable<Transaction> transactions)
		{
			var summary = new Dictionary<string, BankTransactionSummary>();

			foreach (var transaction in transactions)
			{
				//Validar transacción, si no pasa validación no se agrega al reporte
				//Se agrega al reporte de rechazos

				if (!summary.TryGetValue(transaction.BankCode, out var bankSummary))
				{
					bankSummary = new BankTransactionSummary();
					summary[transaction.BankCode] = bankSummary;
				}

				bankSummary.Add(transaction);
			}

			return summary;
		}
	}
}
