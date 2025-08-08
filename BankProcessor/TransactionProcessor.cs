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
		public IDictionary<string, BankTransactionSummary> Process(IEnumerable<Transaction> transactions, ref List<Transaction> rejectedTransactions)
		{
			rejectedTransactions = new List<Transaction>();
			var summary = new Dictionary<string, BankTransactionSummary>();
			var banks = new List<string> { "Bancolombia", "Nu", "Iris", "BancoAgrario", "Colpatria", "Santander" };
			foreach (var transaction in transactions)
			{
				if (transaction != null)
				{
					//Validar transacción, si no pasa validación no se agrega al reporte
					banks.Where(w => w.Contains(transaction.BankCode));

					Decimal accountResult;
					Boolean isValidAccount = decimal.TryParse(transaction.Account, out accountResult);
					Boolean isValidBank = banks.Contains(transaction.BankCode);
					Boolean isValidDeposit = true;

					//Validar valores en depósitos
					if (transaction.TransactionType == "Deposit")
					{
						if (transaction.Amount < 0)
						{
							isValidDeposit = false;
						}
					}

					if (isValidBank && isValidAccount && isValidDeposit)
					{
						if (!summary.TryGetValue(transaction.BankCode, out var bankSummary))
						{
							bankSummary = new BankTransactionSummary();
							summary[transaction.BankCode] = bankSummary;
						}

						bankSummary.Add(transaction);
					}
					else
					{
						//Se agrega al reporte de rechazos
						rejectedTransactions.Add(transaction);
					}
				}
			}
			return summary;
		}
	}
}
