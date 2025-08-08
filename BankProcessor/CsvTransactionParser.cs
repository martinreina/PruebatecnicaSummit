using BankProcessor.Models;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankProcessor
{
	public class CsvTransactionParser : ITransactionParser
	{
		public IEnumerable<Transaction> Parse(Stream fileStream)
		{
			// Implementar el procesamiento del archivo y mapeo de transacciones
			Boolean isFirst = true;
			String line;
			String[] lines;
			List<Transaction> transactions = new List<Transaction>();
			StreamReader sr = new StreamReader(fileStream);
			// Se lee línea por línea el archivo
			while ((line = sr.ReadLine()) != null)
			{
				if (!isFirst)
				{
					if (!string.IsNullOrEmpty(line))
					{
						Transaction transaction = new Transaction();
						lines = line.Split(',');
						//Asignar valores a una transacción y agregar a la lista
						transaction.BankCode = lines[0];
						transaction.Account = lines[1];
						transaction.Amount = Convert.ToDecimal(lines[2], CultureInfo.InvariantCulture);
						transaction.TransactionType = lines[3];
						transaction.Timestamp = Convert.ToDateTime(lines[4], CultureInfo.InvariantCulture);
						transactions.Add(transaction);
					}
				}
				else
				{
					isFirst = false;
				}
			}
			sr.Close();
			return transactions;
		}

	}

}
