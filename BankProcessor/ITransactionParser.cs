using BankProcessor.Models;

namespace BankProcessor
{
	/// <summary>
	/// Interface que define la transformación de las transacciones
	/// </summary>
	public interface ITransactionParser
	{
		/// <summary>
		/// Convierte las transacciones
		/// </summary>
		/// <param name="fileStream"></param>
		/// <returns></returns>
		IEnumerable<Transaction> Parse(Stream fileStream);
	}
}
