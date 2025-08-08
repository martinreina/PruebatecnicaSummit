using BankProcessor;

namespace BankProcessorTest
{
	[TestClass]
	public sealed class TransactionLoaderTest
	{
		[TestMethod]
		public void TestMethod1()
		{
			String path = "C:\\Prueba\\PruebaTecnica.txt";

			TransactionLoader transactionLoader = new TransactionLoader();
			transactionLoader.LoadStreamFile(path);
		}
	}
}
