using BankProcessor.Models;

namespace BankProcessor
{
	/// <summary>
	/// Validaciones básicas
	/// </summary>
	public class BasicTransactionValidator : ITransactionValidator
	{
		private readonly String[] bankAllowed = ["Bancolombia", "Nu", "Iris", "BancoAgrario", "Colpatria", "Santander"];

		public Boolean IsValid(Transaction transaction, out String reason)
		{
			//Validar que la cuenta no sea numérica
			if (!Decimal.TryParse(transaction.Account, out _))
			{
				reason = Resource1.U0001;
				return false;
			}

			if (transaction.TransactionType == TransactionType.Deposit && transaction.Amount < 0)
			{
				reason = Resource1.U0002;
				return false;
			}

			if (transaction.TransactionType == TransactionType.Withdrawal && transaction.Amount > 0)
			{
				reason = Resource1.U0003;
				return false;
			}

			//que esté en la lista de bancos
			if (!this.bankAllowed.Contains(transaction.BankCode))
			{
				reason = Resource1.U0004;
				return false;
			}

			reason = String.Empty;
			return true;
		}
	}


}
