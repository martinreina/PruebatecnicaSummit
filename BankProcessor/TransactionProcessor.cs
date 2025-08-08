using System.Collections.Concurrent;
using BankProcessor.Models;

namespace BankProcessor
{
	/// <summary>
	/// Procesa las transacciones
	/// </summary>
	public class TransactionProcessor
	{
		private readonly ITransactionValidator Validator;

		/// <summary>
		/// Constructor que recibe el validador como DI
		/// </summary>
		/// <param name="validator"></param>
		public TransactionProcessor(ITransactionValidator validator)
		{
			this.Validator = validator;
		}

		/// <summary>
		/// Recibe la lista de transacciones leídas y las valida
		/// </summary>
		/// <param name="transactions"></param>
		/// <returns></returns>
		public (IDictionary<String, BankTransactionSummary> summary, List<(Transaction, String)>)
			Process(IEnumerable<Transaction> transactions)
		{
			ConcurrentDictionary<String, BankTransactionSummary> summary = new ConcurrentDictionary<String, BankTransactionSummary>();
			ConcurrentBag<(Transaction, String)> rejected = new ConcurrentBag<(Transaction, String)>();

			_ = Parallel.ForEach(transactions, transaction =>
			{
				//Validar transacción, si no pasa validación no se agrega al reporte
				if (!this.Validator.IsValid(transaction, out String reason))
				{
					rejected.Add((transaction, reason));
					return;
				}
				//Se agrega al reporte de rechazos

				BankTransactionSummary bankSummary = summary.GetOrAdd(transaction.BankCode, _ => new BankTransactionSummary());
				lock (bankSummary) // evitar condiciones de carrera
				{
					bankSummary.Add(transaction);
				}

			});

			return (summary, rejected.ToList());
		}
	}
}
