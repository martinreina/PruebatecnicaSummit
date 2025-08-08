using BankProcessor.Models;

namespace BankProcessor
{
	/// <summary>
	/// Interface para las validaciones
	/// </summary>
	public interface ITransactionValidator
	{
		/// <summary>
		/// Valida una transacción e indica la razón del error por si falla
		/// </summary>
		/// <param name="transaction"></param>
		/// <param name="reason"></param>
		/// <returns></returns>
		Boolean IsValid(Transaction transaction, out String reason);
	}
}
