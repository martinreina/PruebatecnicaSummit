using BankProcessor.Models;

namespace BankProcessor
{
	/// <summary>
	/// Clase que exporta o imprime el resumen en la Consola
	/// </summary>
	public class ConsoleSummaryExporter : ISummaryTransactionExporter
	{
		/// <summary>
		/// Exporta el resumen en la consola
		/// </summary>
		/// <param name="summary"></param>
		/// <param name="rejected"></param>
		public void Export(IDictionary<String, BankTransactionSummary> summary, List<(Transaction transaction, String reason)> rejected)
		{
			Console.WriteLine($"Resumen de transacciones: {summary.Count}");
			foreach (KeyValuePair<String, BankTransactionSummary> kvp in summary)
			{
				Console.WriteLine($"{kvp.Key}:");
				Console.WriteLine($"  - Depositos: {kvp.Value.DepositCount}, Total: {kvp.Value.DepositTotal}");
				Console.WriteLine($"  - Retiros: {kvp.Value.WithdrawalCount}, Total: {kvp.Value.WithdrawalTotal}");
			}

			Console.WriteLine($"\n=== Transacciones rechazadas: {rejected.Count} ===");

			/*foreach ((Transaction tx, String reason) in rejected)
			{
				Console.WriteLine($"{tx.BankCode},{tx.Account},{tx.Amount},{tx.TransactionType},{tx.Timestamp:O} => {reason}");
			}*/
		}
	}
}
