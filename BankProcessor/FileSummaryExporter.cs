using BankProcessor.Models;

namespace BankProcessor
{
	/// <summary>
	/// Exportador del resumen en archivos
	/// </summary>
	public class FileSummaryExporter : ISummaryTransactionExporter
	{
		private readonly String AcceptedFile;
		private readonly String RejectedFile;

		/// <summary>
		/// Constructor que inicializa las rutas de los archivos
		/// </summary>
		/// <param name="acceptedFile"></param>
		/// <param name="rejectedFile"></param>
		public FileSummaryExporter(String acceptedFile, String rejectedFile)
		{
			this.AcceptedFile = acceptedFile;
			this.RejectedFile = rejectedFile;
		}
		/// <summary>
		/// Exporta el resumen en archivos
		/// </summary>
		/// <param name="summary"></param>
		/// <param name="rejected"></param>
		public void Export(IDictionary<String, BankTransactionSummary> summary, List<(Transaction transaction, String reason)> rejected)
		{
			// Guardar resumen
			List<String> summaryLines =
			[
				"BankCode,DepositCount,DepositTotal,WithdrawalCount,WithdrawalTotal",
				.. summary.Select(kvp =>
					 $"{kvp.Key},{kvp.Value.DepositCount},{kvp.Value.DepositTotal},{kvp.Value.WithdrawalCount},{kvp.Value.WithdrawalTotal}"
				),
			];
			File.WriteAllLines(this.AcceptedFile, summaryLines);

			// Guardar rechazadas
			List<String> rejectedLines =
			[
				"BankCode,Account,Amount,TransactionType,Timestamp,Reason",
				.. rejected.Select(r =>
					 $"{r.transaction.BankCode},{r.transaction.Account},{r.transaction.Amount},{r.transaction.TransactionType},{r.transaction.Timestamp:O},\"{r.reason}\""
				),
			];
			File.WriteAllLines(this.RejectedFile, rejectedLines);
		}
	}
}
