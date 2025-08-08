namespace BankProcessor.Models
{
	/// <summary>
	/// Se encarga de guardar los reportes por banco
	/// </summary>
	public class BankTransactionSummary
	{
		/// <summary>
		/// Número de depósitos
		/// </summary>
		public Int32 DepositCount { get; private set; }
		/// <summary>
		/// Suma total de los depósitos
		/// </summary>
		public Decimal DepositTotal { get; private set; }
		/// <summary>
		/// Número de retiros
		/// </summary>
		public Int32 WithdrawalCount { get; private set; }
		/// <summary>
		/// Suma total de los retiros
		/// </summary>
		public Decimal WithdrawalTotal { get; private set; }

		/// <summary>
		/// Agrega una transacción al resumen
		/// </summary>
		/// <param name="transaction"></param>
		public void Add(Transaction transaction)
		{
			//Agregar transacción para el reporte
			if (transaction.TransactionType == TransactionType.Deposit)
			{
				this.DepositCount++;
				this.DepositTotal += transaction.Amount;
			}
			else if (transaction.TransactionType == TransactionType.Withdrawal)
			{
				this.WithdrawalCount++;
				this.WithdrawalTotal += Math.Abs(transaction.Amount);
			}
		}
	}
}
