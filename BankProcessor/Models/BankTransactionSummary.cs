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
		public Decimal DepositTotal { get; private set; }
		public int WithdrawalCount { get; private set; }
		public Decimal WithdrawalTotal { get; private set; }

		public void Add(Transaction transaction)
		{
			//Validar tipo de transacción
			if (transaction.TransactionType == "Deposit")
			{
				DepositCount = DepositCount + 1;
				DepositTotal = transaction.Amount;
			}
			else
			{
				WithdrawalCount = WithdrawalCount + 1;
				WithdrawalTotal = transaction.Amount;
			}
		}
	}

}
