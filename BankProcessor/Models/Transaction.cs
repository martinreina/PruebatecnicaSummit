namespace BankProcessor.Models
{
	/// <summary>
	/// Representa una transacción bancaria
	/// </summary>
	public class Transaction
	{
		/// <summary>
		/// Código del banco
		/// </summary>
		public String BankCode { get; set; } = string.Empty;
		/// <summary>
		/// Número de cuenta
		/// </summary>
		public String Account { get; set; } = string.Empty;
		/// <summary>
		/// Monto total
		/// </summary>
		public Decimal Amount { get; set; }
		/// <summary>
		/// Tipo de la transacción efectuada
		/// </summary>
		public TransactionType TransactionType { get; set; }
		/// <summary>
		/// Fecha en que se realizó la transacción
		/// </summary>
		public DateTime Timestamp { get; set; }
	}
}
