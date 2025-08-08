using BankProcessor;
using BankProcessor.Models;
using System.Text;

namespace BankProcessosUnitTest
{
	[TestClass]
	public sealed class JsonTransactionParserTest
	{
		[TestMethod]
		public void PrintTest()
		{
			ITransactionParser parser = new JsonTransactionParser();
			byte[] data = Encoding.UTF8.GetBytes("[{\"BankCode\":\"Bancolombia\",\"Account\":\"09352867\",\"Amount\":226638074804.0,\"TransactionType\":\"Deposit\",\"Timestamp\":\"2025-08-05T13:48:32.9901449-05:00\"}]");
			using (MemoryStream memoryStream = new MemoryStream(data))
			{
				IEnumerable<Transaction> transactions = parser.Parse(memoryStream);
				Assert.AreEqual(1, transactions.ToList().Count);
			}

				

			
		}
	}
}
