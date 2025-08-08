using BankProcessor.Models;

namespace BankProcessor
{
	/// <summary>
	/// Interface que permite exportar el resumen 
	/// </summary>
	public interface ISummaryTransactionExporter
	{
		/// <summary>
		/// Exporta el resumen
		/// </summary>
		/// <param name="summary"></param>
		/// <param name="rejected"></param>
		void Export(IDictionary<String, BankTransactionSummary> summary,
			 List<(Transaction transaction, String reason)> rejected);
	}
}
