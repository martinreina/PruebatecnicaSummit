using BankProcessor;

namespace BankProcessorTest
{
	[TestClass]
	public sealed class JsonTransactionParserTest
	{
		[TestMethod]
		public void TestMethod1()
		{
			Stream stream = new MemoryStream();

			JsonTransactionParser transactionLoader = new JsonTransactionParser();
			transactionLoader.Parse(stream);
		}
	}
}
