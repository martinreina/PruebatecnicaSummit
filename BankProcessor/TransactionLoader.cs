using BankProcessor.Models;

namespace BankProcessor
{
	/// <summary>
	/// Carga los archivos de un directorio dado
	/// </summary>
	public static class TransactionLoader
	{
		private static readonly Object lockObject = new Object();

		/// <summary>
		/// Carga los archivos del directorio
		/// </summary>
		/// <param name="path"></param>
		/// <returns></returns>
		public static IEnumerable<Transaction> LoadFiles(String path)
		{
			IEnumerable<String> files = Directory.EnumerateFiles(path, "*.csv")
				.Union(Directory.EnumerateFiles(path, "*.json"));
			List<Transaction> transactions = new List<Transaction>();
			_ = Parallel.ForEach(files, file =>
			{
				//Validar la extensión e invocar el Parser
				ITransactionParser parser = TransactionParserFactory.GetParser(file);
				if (parser != null)
				{
					ReadFileAndParser(parser, file, transactions);
				}
			});
			return transactions;
		}

		/// <summary>
		/// Lee el archivo e invoca el parser
		/// </summary>
		/// <param name="parser"></param>
		/// <param name="file"></param>
		/// <param name="transactions"></param>
		private static void ReadFileAndParser(ITransactionParser parser, String file, List<Transaction> transactions)
		{
			using (FileStream fileStream = new FileStream(file, FileMode.Open, FileAccess.Read))
			{
				lock (lockObject)
				{
					transactions.AddRange(parser.Parse(fileStream));
				}

			}
		}
	}
}
