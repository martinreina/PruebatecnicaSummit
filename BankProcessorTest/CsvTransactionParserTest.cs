using BankProcessor;

namespace BankProcessorTest
{
	[TestClass]
	public sealed class CsvTransactionParserTest
	{
		[TestMethod]
		public void TestMethod1()
		{
			Stream stream = new MemoryStream();

			CsvTransactionParser transactionLoader = new CsvTransactionParser();
			transactionLoader.Parse(stream);
		}
	}
}
