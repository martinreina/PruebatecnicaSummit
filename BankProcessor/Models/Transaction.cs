using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankProcessor.Models
{
	internal class Transaction
	{
		public string BankCode { get; set; } = string.Empty;
		public string Account { get; set; } = string.Empty;
		public decimal Amount { get; set; }
		//TO-DO: Cambiar a enumeración el tipo de transacción
		public string TransactionType { get; set; } = string.Empty;
		public DateTime Timestamp { get; set; }
	}
}
