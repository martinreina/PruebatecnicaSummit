using BankProcessor;
using BankProcessor.Models;

namespace BankProcessorTest
{
	[TestClass]
	public sealed class TransactionProcessorTest
	{
		[TestMethod]
		public void TestMethod1()
		{
			Stream stream = new MemoryStream();
			List<Transaction> transactions = new List<Transaction>();
			Transaction transaction = new Transaction();
			transaction.BankCode = "Bancolombia";
			transaction.Account = "1234";
			transaction.Amount = 100;
			transaction.TransactionType = "Deposit";
			transaction.Timestamp = DateTime.Now;
			transactions.Add(transaction);

			List<Transaction> rejectedTransactions = null;
			TransactionProcessor transactionLoader = new TransactionProcessor();
			transactionLoader.Process(transactions, ref rejectedTransactions);
		}
	}
}
