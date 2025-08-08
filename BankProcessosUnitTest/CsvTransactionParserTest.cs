using BankProcessor;
using BankProcessor.Models;
using System.Text;

namespace BankProcessosUnitTest
{
	[TestClass]
	public sealed class CsvTransactionParserTest
	{
		[TestMethod]
		public void PrintTest()
		{
			ITransactionParser parser = new CsvTransactionParser();
			byte[] data = Encoding.UTF8.GetBytes("BankCode,Account,Amount,TransactionType,Timestamp\r\nSantander,06764373,1384482628074,Deposit,2025-08-05T21:00:11Z");
			using (MemoryStream memoryStream = new MemoryStream(data))
			{
				IEnumerable<Transaction> transactions = parser.Parse(memoryStream);
				Assert.AreEqual(1, transactions.ToList().Count);
			}

				

			
		}
	}
}
