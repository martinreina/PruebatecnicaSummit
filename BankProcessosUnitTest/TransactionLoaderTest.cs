using BankProcessor;
using BankProcessor.Models;
using System.Text;

namespace BankProcessosUnitTest
{
	[TestClass]
	public sealed class TransactionLoaderTest
	{
		[TestMethod]
		public void LoadFilesTest()
		{
			var transactions = TransactionLoader.LoadFiles("Files");
			Assert.AreEqual(300, transactions.Count());
		}
	}
}
