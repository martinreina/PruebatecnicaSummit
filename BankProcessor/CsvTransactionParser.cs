using System.Globalization;
using BankProcessor.Models;

namespace BankProcessor
{
	/// <summary>
	/// Parser para procesar las transacciones de un archivo csv
	/// </summary>
	public class CsvTransactionParser : ITransactionParser
	{
		private const Int32 IndexColumnBankCode = 0;
		private const Int32 IndexColumnAccount = 1;
		private const Int32 IndexColumnAmount = 2;
		private const Int32 IndexColumnTransactionType = 3;
		private const Int32 IndexColumnTimeStamp = 4;

		/// <summary>
		/// Transforma el archivo en transacciones
		/// </summary>
		/// <param name="fileStream"></param>
		/// <returns></returns>
		public IEnumerable<Transaction> Parse(Stream fileStream)
		{
			// Implementar el procesamiento del archivo y mapeo de transacciones
			List<Transaction> transactions = [];
			String contentFile = Helper.StreamToString(fileStream);
			Char[] newlineDelimiters = ['\r', '\n'];
			String[] lines = contentFile.Split(newlineDelimiters, StringSplitOptions.RemoveEmptyEntries);
			Boolean firstColumn = false;
			foreach (String line in lines)
			{
				if (!firstColumn)
				{
					firstColumn = true;
					continue;
				}
				String[] columns = line.Split(',');
				Transaction transaction = new();
				transaction.BankCode = columns[CsvTransactionParser.IndexColumnBankCode];
				transaction.Account = columns[CsvTransactionParser.IndexColumnAccount];
				transaction.Amount = Decimal.Parse(columns[CsvTransactionParser.IndexColumnAmount], CultureInfo.InvariantCulture);
				transaction.TransactionType = (TransactionType)Enum.Parse(typeof(TransactionType), columns[CsvTransactionParser.IndexColumnTransactionType]);
				_ = DateTime.TryParseExact(columns[CsvTransactionParser.IndexColumnTimeStamp], "yyyy-MM-ddTHH:mm:ssZ",
					CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateFromFile);
				transaction.Timestamp = dateFromFile;
				transactions.Add(transaction);
			}

			return transactions;
		}
	}
}
