using System;
using System.Diagnostics.CodeAnalysis;

namespace Common
{
	/// <summary>
	/// Clase q1que maneja las constantes generales del aplicativo
	/// </summary>
	[ExcludeFromCodeCoverage]
	public class Constants
	{
		#region Secrets Manager

		/// <summary>
		/// Nombre de la llave de la variable de entorno donde se guarda el nombre de la tabla de auditoría para QLDB
		/// </summary>
		//public static String AuditTableKey = "AuditTable";		

		/// <summary>
		/// Llave en Secrets Manager que corresponde a la llave del connection string
		/// </summary>
		public static String SecretsDataRDSConnectionKey = "RDSConnectionString";

		public static String GoogleCredentialKey = "GoogleCredential";

		/// <summary>
		/// Llave en Secrets Manager que corresponde a la llave del User Settings
		/// </summary>
		public static String SecretsDataUserPoolKey = "DataUserPool";

		/// <summary>
		/// Llave en Secrets Manager que corresponde a la llave de validación de Montos
		/// </summary>
		public static String SecretsDataAmountLimits = "DataAmountLimits";

		/// <summary>
		/// Llave en Secrets Manager que corresponde a la llave del Usuario Api
		/// </summary>
		public static String SecretsDataUserApi = "DataUserApi";


		/// <summary>
		/// Llave en Secrets Manager que corresponde a la llave del contenido del archivo de certificado de Dann para cifrado
		/// </summary>
		public static String SecretsContentDannCertFileKey = "ContentDannCertFile";

		/// <summary>
		/// Llave en Secrets Manager que corresponde a la llave del contenido del archivo de certificado de ACH para cifrado
		/// </summary>
		public static String SecretsContentAchCertFileKey = "ContentAchCertFile";

		/// <summary>
		/// Llave en Secrets Manager que corresponde a la llave de la llave privada de Dann para cifrado
		/// </summary>
		public static String SecretsDannPrivateEncodedKeyKey = "DannPrivateEncodedKey";

		#endregion

		#region Enviroment Variables
		/// <summary>
		/// Llave de la variable que nos proporciona el nombre del secreto donde se guardará información sensible
		/// </summary>
		public static String SecretsNameKey = "SecureSecret";

		/// <summary>
		/// Nombre de la llave de la variable de entorno donde se guarda la ruta del host de servicios para validar transacciones entrantes
		/// </summary>
		public static String ServiceValidationHostKey = "ServiceValidationHost";

		/// <summary>
		/// Nombre variable de entorno donde se guarda la ruta del host Integrador PSE.
		/// </summary>
		public static String ServiceIntegratorHostKey = "IntegratorHost";

		/// <summary>
		/// Nombre variable de entorno donde se guarda la ruta del host del deposito PSE.
		/// </summary>
		public static String ServiceDepositsHostKey = "DepositsHost";

		/// <summary>
		/// Nombre variable de entorno donde se guarda la ruta del host del Api del deposito PSE.
		/// </summary>
		public static String ServiceDepositsApiIdKey = "DepositsApiId";


		/// <summary>
		/// Variable de entorno que contiene el Host del servicio de Mambu
		/// </summary>
		public static String ServiceMambuHostKey = "MambuHost";

		/// <summary>
		/// Variable de entorno que contiene el nombre del bucket s3 para almacenar archivos
		/// </summary>
		public static String UploadFilesBucketS3Key = "UploadFilesBucketS3";

		/// <summary>
		/// Variable de entorno que contiene el número de cuenta contable para la conciliación
		/// </summary>
		public static String AccountingAccountKey = "ConciliationAccountingAccount";

		/// <summary>
		/// Variable de entorno que contiene el nombre del host de Mambu 
		/// para el envío de las transacciones de devolución a contabilidad
		/// </summary>
		public static String AccountingEndPointMambuName = "AccountingEndPointMambu";

		/// <summary>
		/// Variable de entorno que contiene el código de la sucursal para la transacción contable
		/// </summary>
		public static String BranchCodeKey = "ConciliationBranchCode";


		/// <summary>
		/// Variable de entorno que contiene el códgio del centro de costo para la transacción contable
		/// </summary>
		public static String CostCenterCodeKey = "ConciliationCostCenterCode";

		/// <summary>
		/// Variable de entorno que contiene el código del calendario actual
		/// </summary>
		public static String CalendarCodeKey = "CalendarCode";

		/// <summary>
		/// Variable de entorno que contiene el número de días permitidos para ejecutar una conciliación
		/// </summary>
		public static String NumberDaysAllowedKey = "NumberDaysAllowed";

		/// <summary>
		/// Variable de entorno que contiene el valor para validacion de datos discrecionales
		/// </summary>
		public static String SendDiscretionalData = "SendDiscretionalData";

		/// <summary>
		/// Nombre del bucket en donde se subiran los archivos
		/// </summary>
		public static String ACHCloudFilesBucketName = "ACHCloudFilesBucketName";

		public static String PUCRepublicBankKey = "PUCRepublicBank";

		public static String PUCTRXReceivedKey = "PUCTRXReceived";

		public static String PUCTRXSentKey = "PUCTRXSent";

		public static String ACHAccountNumberKey = "ACHAccountNumber";

		public static String ACHIdentificationThirdKey = "ACHIdentificationThird";

		#region Variables que se utilizan para el servicio del Orquestador
		public static String HostServiceFDR = "HostServiceFDR";
		public static String EndPointServiceFDR = "EndPointServiceFDR";
		public static String ApiKeyHeaderServiceFDR = "ApiKeyHeaderServiceFDR";
		public static String HostHeaderServiceFDR = "HostHeaderServiceFDR";
		#endregion

		/// <summary>
		///Encabezado hots servicio conciliación crédito PSE
		/// </summary>
		#region PSE conciliation
		public static String HostCreditConciliationKey = "HostCreditConciliation";
		public static String ServiceConciliationCreditHostKey = "ServiceConciliationCreditHost";
		public static String ContentTypeKey = "ContentType";
		public static String ServiceXapiGwApiIdKey = "ServiceXapiGwApiId";
		#endregion

		#endregion

		#region Constants
		/// <summary>
		/// Nombre de Ledger en QLDB
		/// </summary>
		public static String EncodingISO88591 = "ISO-8859-1";
		public static String QldbLedgerNameKey = "QldbLedgerName";

		public static String UserPoolIdKey = "userPoolId";
		public static String ClientIdKey = "clientId";

		public static String GoogleApplicationNameKey = "GoogleApplicationName";
		public static String GoogleFolderIdKey = "GoogleFolderId";		

		public static String PrenotificationServiceName = "PrenotificationService";
		public static String PrenotificationPrefix = "P";

		public static String TransferenceServiceName = "TransferenceService";
		public static String TransferencePrefix = "T";
		public static Char BlankPaddingCharacter = ' ';
		public static Char ZeroPaddingCharacter = '0';
		public static String ACHDateFormat = "yyyyMMdd";
		public static String ACHTimeFormat = "HHmm";

		public static String ACHCode = "0010100";
		public static String ACHCheckingDigit = "6";
		public static String ACHName = "ACH COLOMBIA";
		public static String FDRCode = "0001637";
		public static String FDRCheckingDigit = "9";
		public static String FDRName = "DANN REGIONAL";
		public static String PrenotificationPayReference = "00000                     Prenotificacion de IRIS    ";
		public static String BatchDescription = "TRASLADOS";
		public static Int32 BlockSize = 106;

		/// <summary>
		/// Constante para obtener la validación de montos
		/// </summary>
		public static String LimitInitialA = "initialLimitA";
		public static String LimitFinalA = "finalLimitA";
		public static String LimitInitialB = "initialLimitB";
		public static String LimitFinalB = "finalLimitB";
		public static String LimitInitialC = "initialLimitC";
		public static String LimitFinalC = "finalLimitC";

		public static String UserApiKey = "user";
		public static String PasswordApiKey = "password";		

		public static String TransactionsResponseEventDetailType = "TransactionsResponse";
		public static String SourceEventResponseDigitalBank = "ACH.Iris";
		public static String SourceEventResponseMambu = "ACH.Mambu";
		public static Int32 CyclesToAceptedTransactions = 3;
		public static Int32 ColombianUtcOffset = -5;
		public static String ColombianUtcOffsetValue = "-05:00";
		public static Int32 FinalCycle = 5;
		public static Int16 CycleMambuNotQuery = 5;

		public static String ProviderFactoryName = "NpgsqlFactory";

		public static Int16 RejectionIdConciliation = 33;
		public static String RejectionCodeConciliation = "99";
		public static String RejectionDescriptionConciliation = "Rechazo validacion transfer";
		public static Int16 RejectionIdSebra = 34;
		public static String RejectionCodeSebra = "00";
		public static String RejectionDescriptionSebra = "Rechazo validacion transfer";

		public static String ChannelIdConciliation = "ach_companies_reconciliation";
		public static String ChannelIdSebra = "ach_companies_sebra";
		public static String ChannelIdGMF = "iris_fee_adjust"; //Canal de impuestos GMF

		public static String CreditOperationTypeSebra = "Crédito";
		public static String DebitOperationTypeSebra = "Débito";

		public static String[] CreditDevolutionCodes = { "21", "31", "51" };
		public static String[] DebitDevolutionCodes = { "26", "36", "56" };
		public static String[] CreditTransferenceCodes = { "22", "32", "52" };
		public static String[] DebitTransferenceCodes = { "27", "37", "55" };
		public static String[] CreditPrenotificationCodes = { "23", "33", "53" };
		public static String[] DebitPrenotificationCodes = { "28", "38", "57" };

		public static String AcceptedTransactionStatus = "Aceptado";
		public static String RejectedTransactionStatus = "Rechazado";

		public static String[] CharactersNACHAM = {
				"a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n",
				"ñ", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z",
				"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
				".", ",", ";", ":", "-", "*", "/", "&", "#", "$", "%", "=", " "
		};

		#region Constantes Carga archivo Nacha-m AHC
		public static String AHCCustomerDocumentNumber = "8300785126";
		public static String ACHCustomerName = "PSE";
		public static String ACHBatchDesciption = "PAGOS PSE";
		public static String ACHOriginatorInstitutionCode = "00001101";
		#endregion

		#region Constantes para servicio de Conciliación
		public static String StartTimeFormat = "yyyy-MM-ddTHH:mm:00";
		public static String EndTimeFormat = "yyyy-MM-ddTHH:mm:59";

		/// <summary>
		/// Código Transacción: 
		/// Devolución Crédito - Cuenta Corriente
		/// </summary>
		public static String CodeTransactionDCCC = "21";
		/// <summary>
		/// Código Transacción: 
		/// Devolución Crédito - Cuenta de Ahorro
		/// </summary>
		public static String CodeTransactionDCCA = "31";
		/// <summary>
		/// Código Transacción: 
		/// Devolución Crédito - Depósito Eléctronico
		/// </summary>
		public static String CodeTransactionDCDE = "51";

		/// <summary>
		/// Código Transacción: 
		/// Devolución Débito - Cuenta Corriente
		/// </summary>
		public static String CodeTransactionDDCC = "26";
		/// <summary>
		/// Código Transacción: 
		/// Devolución Débito - Cuenta de Ahorro
		/// </summary>
		public static String CodeTransactionDDCA = "36";
		/// <summary>
		/// Código Transacción: 
		/// Devolución Débito - Depósito Eléctronico
		/// </summary>
		public static String CodeTransactionDDDE = "56";

		/// <summary>
		/// Código Transacción: 
		/// Prenotificación Crédito - Cuenta Corriente
		/// </summary>
		public static String CodeTransactionPCC = "23";
		/// <summary>
		/// Código Transacción: 
		/// Prenotificación Crédito - Cuenta de Ahorro
		/// </summary>
		public static String CodeTransactionPCA = "33";
		/// <summary>
		/// Código Transacción: 
		/// Prenotificación Crédito - Depósito Eléctronico
		/// </summary>
		public static String CodeTransactionPDE = "53";


		/// <summary>
		/// Código Transacción: 
		/// Prenotificación Débito - Cuenta Corriente
		/// </summary>
		public static String CodeTransactionPDCC = "28";
		/// <summary>
		/// Código Transacción: 
		/// Prenotificación Débito - Cuenta de Ahorro
		/// </summary>
		public static String CodeTransactionPDCA = "38";
		/// <summary>
		/// Código Transacción: 
		/// Prenotificación Débito - Depósito Eléctronico
		/// </summary>
		public static String CodeTransactionPDDE = "57";


		/// <summary>
		/// Código Transacción: 
		/// Transacción Crédito - Cuenta Corriente
		/// </summary>
		public static String CodeTransactionTCC = "22";
		/// <summary>
		/// Código Transacción: 
		/// Transacción Crédito - Cuentas de Ahorro
		/// </summary>
		public static String CodeTransactionTCA = "32";
		/// <summary>
		/// Código Transacción: 
		/// Transacción Crédito - Depósito Electrónico
		/// </summary>
		public static String CodeTransactionTDE = "52";


		/// <summary>
		/// Código Transacción: 
		/// Transacción Débito - Cuenta Corriente
		/// </summary>
		public static String CodeTransactionTDCC = "27";
		/// <summary>
		/// Código Transacción: 
		/// Transacción Débito - Cuentas de Ahorro
		/// </summary>
		public static String CodeTransactionTDCA = "37";
		/// <summary>
		/// Código Transacción: 
		/// Transacción Débito - Depósito Electrónico
		/// </summary>
		public static String CodeTransactionTDDE = "55";
		#endregion
		#endregion

	}
}
