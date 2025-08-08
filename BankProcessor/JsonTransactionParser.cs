using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using BankProcessor.Models;
using Newtonsoft.Json;

namespace BankProcessor
{
	public class JsonTransactionParser : ITransactionParser
	{
		public IEnumerable<Transaction> Parse(Stream fileStream)
		{
			String line;
			List<Transaction> transactions = new List<Transaction>();
			StreamReader sr = new StreamReader(fileStream);
			while ((line = sr.ReadLine()) != null)
			{
				if (!string.IsNullOrEmpty(line))
				{
					transactions = JsonConvert.DeserializeObject<List<Transaction>>(line);
				}
			}
			return transactions;
		}
	}

}
