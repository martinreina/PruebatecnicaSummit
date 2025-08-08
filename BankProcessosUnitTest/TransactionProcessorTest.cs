using BankProcessor;
using BankProcessor.Models;
using System.Text;

namespace BankProcessosUnitTest
{
	[TestClass]
	public sealed class TransactionProcessorTest
	{
		[TestMethod]
		public void LoadFilesTest()
		{
			Transaction transaction = new Transaction();
			transaction.BankCode = "Nu";
			transaction.Amount = 100;
			transaction.Account = "123";
			transaction.TransactionType = TransactionType.Deposit;
			transaction.Timestamp = DateTime.Now;
			List<Transaction> transactions = new List<Transaction>();
			transactions.Add(transaction);
			ITransactionValidator validator = new DummyValidator();
			TransactionProcessor processor = new TransactionProcessor(validator);
			var result = processor.Process(transactions);
			Assert.AreEqual(1, result.summary.Count);
		}
	}
}
