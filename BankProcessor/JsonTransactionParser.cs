using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankProcessor
{
	public class JsonTransactionParser : ITransactionParser
	{
		public IEnumerable<Transaction> Parse(Stream fileStream)
		{
			// Implementar el procesamiento del archivo y mapeo de transacciones
			throw new NotImplementedException();
		}
	}

}
