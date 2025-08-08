using BankProcessor;
using BankProcessor.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankProcessosUnitTest
{
	public class DummyValidator : ITransactionValidator
	{
		public Boolean IsValid(Transaction transaction, out String reason)
		{
			reason = "";
			return true;
		}
	}
}
