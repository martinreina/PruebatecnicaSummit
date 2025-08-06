using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace BankProcessor.Models
{
	internal class BankTransactionSummary
	{
		public int DepositCount { get; private set; }
		public decimal DepositTotal { get; private set; }
		public int WithdrawalCount { get; private set; }
		public decimal WithdrawalTotal { get; private set; }

		public void Add(Transaction transaction)
		{
			//Agregar transacción para el reporte
		}
	}
}
