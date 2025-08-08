using BankProcessor;
using BankProcessor.Models;

namespace BankProcessosUnitTest
{
	[TestClass]
	public sealed class BasicTransactionValidatorTest
	{
		[TestMethod]
		public void IsValidTrue()
		{
			ITransactionValidator basicTransactionValidator = new BasicTransactionValidator();
			Transaction transaction = new Transaction();
			transaction.BankCode = "Nu";
			transaction.Amount = 100;
			transaction.Account = "123";
			transaction.TransactionType = TransactionType.Deposit;
			transaction.Timestamp = DateTime.Now;
			Boolean isValid = basicTransactionValidator.IsValid(transaction, out String reason);
			Assert.IsTrue(isValid);
		}

		[TestMethod]
		public void IsValidFalseAccount()
		{
			ITransactionValidator basicTransactionValidator = new BasicTransactionValidator();
			Transaction transaction = new Transaction();
			transaction.BankCode = "Nu";
			transaction.Amount = 100;
			transaction.Account = "123B";
			transaction.TransactionType = TransactionType.Deposit;
			transaction.Timestamp = DateTime.Now;
			Boolean isValid = basicTransactionValidator.IsValid(transaction, out String reason);
			Assert.IsFalse(isValid);
			Assert.AreEqual("Cuenta alfanumérica", reason);
		}

		[TestMethod]
		public void IsValidFalseDepositNegative()
		{
			ITransactionValidator basicTransactionValidator = new BasicTransactionValidator();
			Transaction transaction = new Transaction();
			transaction.BankCode = "Nu";
			transaction.Amount = -100;
			transaction.Account = "123";
			transaction.TransactionType = TransactionType.Deposit;
			transaction.Timestamp = DateTime.Now;
			Boolean isValid = basicTransactionValidator.IsValid(transaction, out String reason);
			Assert.IsFalse(isValid);
			Assert.AreEqual("El Deposito no puede ser negativo", reason);
		}

		[TestMethod]
		public void IsValidFalseWithdrawal()
		{
			ITransactionValidator basicTransactionValidator = new BasicTransactionValidator();
			Transaction transaction = new Transaction();
			transaction.BankCode = "Nu";
			transaction.Amount = 100;
			transaction.Account = "123";
			transaction.TransactionType = TransactionType.Withdrawal;
			transaction.Timestamp = DateTime.Now;
			Boolean isValid = basicTransactionValidator.IsValid(transaction, out String reason);
			Assert.IsFalse(isValid);
			Assert.AreEqual("El retiro debe ser negativo", reason);
		}

		[TestMethod]
		public void IsValidFalseBankAllowed()
		{
			ITransactionValidator basicTransactionValidator = new BasicTransactionValidator();
			Transaction transaction = new Transaction();
			transaction.BankCode = "OtroBanco";
			transaction.Amount = -100;
			transaction.Account = "123";
			transaction.TransactionType = TransactionType.Withdrawal;
			transaction.Timestamp = DateTime.Now;
			Boolean isValid = basicTransactionValidator.IsValid(transaction, out String reason);
			Assert.IsFalse(isValid);
			Assert.AreEqual("El banco no está permitido", reason);
		}
	}
}
