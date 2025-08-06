using BankProcessor.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankProcessor
{
	public interface ITransactionParser
	{
		IEnumerable<Transaction> Parse(Stream fileStream);
	}
}
