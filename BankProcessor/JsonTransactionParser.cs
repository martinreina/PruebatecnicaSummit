using BankProcessor.Models;
using Newtonsoft.Json;

namespace BankProcessor
{
	/// <summary>
	/// Transforma las transacciones de un archivo JSON
	/// </summary>
	public class JsonTransactionParser : ITransactionParser
	{
		/// <summary>
		/// Transforma las transacciones
		/// </summary>
		/// <param name="fileStream"></param>
		/// <returns></returns>
		public IEnumerable<Transaction> Parse(Stream fileStream)
		{
			// Implementar el procesamiento del archivo y mapeo de transacciones
			String contentFile = Helper.StreamToString(fileStream);
			return JsonConvert.DeserializeObject<List<Transaction>>(contentFile);
		}
	}

}
