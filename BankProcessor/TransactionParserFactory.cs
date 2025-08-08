namespace BankProcessor
{
	/// <summary>
	/// Fábrica para crear un parser
	/// </summary>
	public static class TransactionParserFactory
	{
		/// <summary>
		/// Devuelve un Parser dependiendo de la extensión del archivo
		/// </summary>
		/// <param name="pathFile"></param>
		/// <returns></returns>
		public static ITransactionParser GetParser(String pathFile)
		{
			FileInfo fileiInfo = new FileInfo(pathFile);

			if (fileiInfo.Extension == ".csv")
			{
				return new CsvTransactionParser();
			}
			else if (fileiInfo.Extension == ".json")
			{
				return new JsonTransactionParser();
			}
			return new CsvTransactionParser();
		}
	}
}
