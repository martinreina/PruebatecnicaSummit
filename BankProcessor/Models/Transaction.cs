using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankProcessor.Models
{
	public class Transaction
	{
		public String BankCode { get; set; } = String.Empty;
		public String Account { get; set; } = String.Empty;
		public Decimal Amount { get; set; }
		//TO-DO: Cambiar a enumeración el tipo de transacción
		public String TransactionType { get; set; } = String.Empty;
		public DateTime Timestamp { get; set; }
	}
}
