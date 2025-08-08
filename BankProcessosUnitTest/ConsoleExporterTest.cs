using BankProcessor;
using BankProcessor.Models;

namespace BankProcessosUnitTest
{
	[TestClass]
	public sealed class ConsoleExporterTest
	{
		[TestMethod]
		public void PrintTest()
		{
			ISummaryTransactionExporter exporter = new ConsoleSummaryExporter();
			Transaction transaction = new Transaction();
			transaction.BankCode = "Nu";
			transaction.Amount = 100;
			transaction.Account = "123";
			transaction.TransactionType = TransactionType.Deposit;
			transaction.Timestamp = DateTime.Now;

			BankTransactionSummary transactionSummary = new BankTransactionSummary();
			transactionSummary.Add(transaction);
			IDictionary<String, BankTransactionSummary> summary = new Dictionary<String, BankTransactionSummary>();
			summary.Add("Nu", transactionSummary);
			List<(Transaction, String)> rejected = new List<(Transaction, string)>();
			rejected.Add((transaction, "Error"));
			exporter.Export(summary, rejected);
			Assert.IsTrue(summary.Count > 0);
		}
	}
}
