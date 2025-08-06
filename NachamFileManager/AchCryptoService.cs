using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Security;
using System.Numerics;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace CryptoACHFile
{
	/// <summary>
	/// Clase encargada de manejar el cifrado y descifrado de los archivos de ACH
	/// </summary>
	public class AchCryptoService
	{
		private const String envelopeConts = "envelope";
		private const String signedDataConts = "signedData";
		public static StringBuilder Log { get; set; }

		static AchCryptoService()
		{
			Log = new StringBuilder();
		}

		/// <summary>
		/// Decifra un archivo recibido de ACH
		/// </summary>
		/// <param name="contentFileBytes">Array de bytes del archivo *.env</param>
		/// <param name="privateEncodedKey">Llave privada del certificado de Dann</param>
		/// <returns></returns>
		public static String Decrypt(byte[] contentFileBytes, String privateEncodedKey)
		{
			if (String.IsNullOrEmpty(privateEncodedKey))
			{
				Log.AppendLine("El certificado privado del banco se encuentra vacío");
				return "";
			}
			//Llave encriptada y codificada en Base64. Campo encryptedKey del archivo env
			String encryptedKey = "";
			//Contenido cifrado y codificado en Base64. Campo encryptedContent del archivo env
			String encryptedContent = "";
			//Utilizado para el IV
			BigInteger identifier = new BigInteger();
			Log.AppendLine("Inicia el proceso de descifrado");

			//TO-DO: Validar que el archivo sea un XML

			//1. Se lee el contenido del archivo para obtener los datos
			String contentFile = Encoding.UTF8.GetString(contentFileBytes);
			XmlDocument xml = new XmlDocument();
			xml.LoadXml(contentFile);

			XmlNode xmlIdentifier = xml.SelectSingleNode("//identifier");
			if (xmlIdentifier != null)
			{
				identifier = BigInteger.Parse(xmlIdentifier.InnerText);
			}

			XmlNode xmlEncryptedKey = xml.SelectSingleNode("//encryptedKey");
			if (xmlEncryptedKey != null)
			{
				encryptedKey = xmlEncryptedKey.InnerText;
			}

			XmlNode xmlEncryptedContent = xml.SelectSingleNode("//encryptedContent");
			if (xmlEncryptedContent != null)
			{
				encryptedContent = xmlEncryptedContent.InnerText;
			}

			//2.  Se coge la llave privada del certificado de DANN y se usa para descifrar con RSA/Pkcs1
			//(keyEncryptionAlgorithm) la llave (encryptedKey) que viene en el archivo env
			Log.AppendLine("Inicializar la llave privada");
			byte[] privateKeyRaw = Convert.FromBase64String(privateEncodedKey);
			RSACryptoServiceProvider provider = new RSACryptoServiceProvider();
			provider.ImportPkcs8PrivateKey(new ReadOnlySpan<byte>(privateKeyRaw), out _);
			RsaSecurityKey rsaSecurityKey = new RsaSecurityKey(provider);
			Log.AppendLine("Llave privada inicializada");
			byte[] decryptedKey = DecryptRSA(rsaSecurityKey, encryptedKey);
			if(decryptedKey == null)
			{
				Log.AppendLine("El certificado privado no concuerda con el archivo cifrado");
				return "";
			}
			Log.AppendLine("Se descifra la llave encriptada del archivo");
			//3.  Calcular el IV, se cifra con AES/CBC/PKCS7
			byte[] ivBytes = CalculateIV(identifier, decryptedKey);
			Log.AppendLine("Se calcula el IV");
			//4.  Se descifra el contenido del archivo (encryptedContent) con AES/CBC/PKCS7 (contentEncryptionAlgorithm)
			//y se utiliza el IV y la llave obtenida
			Log.AppendLine("Se va a descifrar el contenido del archivo, con la llave y el IV");
			String decipheredContent = DecryptAES(encryptedContent, decryptedKey, ivBytes);
			String contentInfo = "";
			//5.  Se decodifica el contenido que está en base64 y se obtiene el XML
			if (!String.IsNullOrEmpty(decipheredContent))
			{
				XmlDocument xmlDeciphered = new XmlDocument();
				xmlDeciphered.LoadXml(decipheredContent);
				XmlNode xmlContentInfo = xmlDeciphered.SelectSingleNode("//contentInfo");
				if (xmlContentInfo != null)
				{
					Log.AppendLine("Contenido descifrado");
					contentInfo = xmlContentInfo.InnerXml;
				}
				else
				{
					Log.AppendLine("El contenido descifrado no se encontró");
				}
			}
			else
			{
				Log.AppendLine("El contenido cifrado no se logró descifrar");
			}

			return contentInfo;
		}

		/// <summary>
		/// Método usado para calcular el Vector de inicialización con el serial del certificado
		/// y la llave
		/// </summary>
		/// <param name="identifier"></param>
		/// <param name="decryptedKey"></param>
		/// <returns></returns>
		private static byte[] CalculateIV(BigInteger identifier, byte[] decryptedKey)
		{
			Int32 blockSize = 16;
			byte[] idBytes = identifier.ToByteArray(false, true);
			byte[] ivBytes = new byte[blockSize - 1];
			byte[] iv = new byte[16];
			if (idBytes.Length >= blockSize)
			{
				byte[] idByteMenosSignificativo = new byte[blockSize - 1];
				Array.Copy(idBytes, (idBytes.Length - blockSize) + 1, idByteMenosSignificativo, 0, idByteMenosSignificativo.Length);
				ivBytes = EncryptAES(decryptedKey, idByteMenosSignificativo, iv);
			}
			else
			{
				ivBytes = EncryptAES(decryptedKey, idBytes, iv);
			}
			return ivBytes;
		}

		/// <summary>
		/// Cifra un archivo al formato de ACH, generando un archivo *.env
		/// </summary>
		/// <param name="contentFileBytes">Array de bytes del archivo comprimido con los registros</param>
		/// <param name="contentAchCertFile">Certificado de ACH en formato pem</param>
		/// <param name="contentDannCertFile">Certificado de DANN en formato pem</param>
		/// <param name="dannPrivateEncodedKey">Llave privada del certificado de Dann</param>
		/// <returns></returns>
		public static String Encrypt(byte[] contentFileBytes, String contentAchCertFile, String contentDannCertFile,
		String dannPrivateEncodedKey)
		{
			Log.AppendLine("Inicia el proceso de cifrado");
			//1. Se inicializan las llaves
			if (String.IsNullOrEmpty(contentAchCertFile))
			{
				Log.AppendLine("El certificado público de ACH se encuentra vacío");
				return "";
			}
			if (String.IsNullOrEmpty(contentDannCertFile))
			{
				Log.AppendLine("El certificado público del banco se encuentra vacío");
				return "";
			}
			if (String.IsNullOrEmpty(dannPrivateEncodedKey))
			{
				Log.AppendLine("El certificado privado del banco se encuentra vacío");
				return "";
			}
			X509Certificate2 achCert = null;
			X509Certificate2 dannCert = null;
			try
			{
				achCert = new X509Certificate2(Convert.FromBase64String(contentAchCertFile));
				if (!ValidateCertificate(achCert))
				{
					Log.AppendLine("El certificado público de ACH se encuentra vencido");
					return "";
				}
			}
			catch (Exception)
			{
				Log.AppendLine("No se logró cargar el contenido del certificado público de ACH, valide que sea el correcto");
				return "";
			}

			try
			{
				dannCert = new X509Certificate2(Convert.FromBase64String(contentDannCertFile));
				if (!ValidateCertificate(dannCert))
				{
					Log.AppendLine("El certificado público del banco se encuentra vencido");
					return "";
				}
			}
			catch (Exception)
			{
				Log.AppendLine("No se logró cargar el contenido del certificado público del banco, valide que sea el correcto");
				return "";
			}

			
			if (achCert == null)
			{
				return "";
			}

			if (achCert.PublicKey == null)
			{
				Log.AppendLine("El certificado de ACH no contiene la parte pública");
				return "";
			}

			if (dannCert == null)
			{
				return "";
			}

			if (dannCert.PublicKey == null)
			{
				Log.AppendLine("El certificado del banco no contiene la parte pública");
				return "";
			}

			BigInteger dannSerial = BigInteger.Parse(dannCert.SerialNumber, NumberStyles.AllowHexSpecifier);
			BigInteger achSerial = BigInteger.Parse(achCert.SerialNumber, NumberStyles.AllowHexSpecifier);

			//Inicializar proveedor de RSA con la llave pública de ACH
			Log.AppendLine("Inicializar proveedor de RSA con la llave pública de ACH");
			RSACryptoServiceProvider publicKeyProvider = new RSACryptoServiceProvider();
			publicKeyProvider.ImportRSAPublicKey(new ReadOnlySpan<byte>(achCert.GetPublicKey()), out _);


			//Inicializar proveedor de RSA con la llave privada de DANN
			Log.AppendLine("Inicializar proveedor de RSA con la llave privada del banco");
			byte[] privateKeyRaw = Convert.FromBase64String(dannPrivateEncodedKey);
			RSACryptoServiceProvider providerPrivate = new RSACryptoServiceProvider();
			providerPrivate.ImportPkcs8PrivateKey(new ReadOnlySpan<byte>(privateKeyRaw), out _);

			//2. Se genera la firma del archivo: se genera el encryptedDigest con SHA256withRSA
			// usando la llave privada de DANN
			byte[] signature = providerPrivate.SignData(contentFileBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

			//3. Se arma el XML con los datos  del certificado de DANN y los firmados
			Log.AppendLine("Se arma el XML con los datos  del certificado");
			SignedData signed = new SignedData();
			signed.Version = "1";
			signed.SignerInfo = new SignerInfo();
			signed.SignerInfo.Certificate = contentDannCertFile; //Certificado de Dann con llave pública
			signed.SignerInfo.SignatureAlgorithm = "SHA256withRSA";
			signed.SignerInfo.CertificateInfo = new CertificateInfo();
			signed.SignerInfo.CertificateInfo.Issuer = dannCert.Subject;
			signed.SignerInfo.CertificateInfo.Serial = dannSerial.ToString();
			signed.ContentInfo = Convert.ToBase64String(contentFileBytes);
			signed.EncryptedDigest = Convert.ToBase64String(signature);

			String xml = "";
			xml = XmlSerialize<SignedData>(signed, signedDataConts);

			//4. Se genera una llave aleatoria para cifrar el archivo
			byte[] key;
			using (Aes myAes = Aes.Create())
			{
				myAes.GenerateKey();
				key = myAes.Key;
			}
			//5. Se obtiene el serial del certificado de DANN y se valida si completa los 16bytes, para usar como IV

			if (dannSerial.GetByteCount() < 20)
			{
				dannSerial = ConcatenateRandom(dannSerial, 20);
			}

			byte[] ivBytes = CalculateIV(dannSerial, key);

			//6. Se cifra el XML con AES/CBC/PKCS7 con la llave pública de ACH, IV del serial de DANN y la llave aleatoria
			// y se genera el encryptedContent
			Log.AppendLine("Se cifra el XML generado");
			byte[] encryptedContentBytes = EncryptAES(key, xml, ivBytes);
			String contentEncrypt = Convert.ToBase64String(encryptedContentBytes);

			//7. Se cifra la llave con RSA/Pkcs1 para poderla enviar, usando la llave pública de ACH y sin IV
			RsaSecurityKey rsaSecurityKey = new RsaSecurityKey(publicKeyProvider);
			byte[] encryptedKeyBytes = EncryptRSA(rsaSecurityKey, key);
			String encryptedKey = Convert.ToBase64String(encryptedKeyBytes);
			Log.AppendLine("Se arma el archivo XML que será el env");
			//8. Se arma el archivo XML que será el env, con los datos cifrados y los datos del certificado de ACH
			//Se le agregan más números aleatorios al IV
			dannSerial = ConcatenateRandom(dannSerial, 20);
			String ivValue = dannSerial.ToString();
			Envelope env = new Envelope();
			env.Version = "1";
			env.Identifier = ivValue;
			env.Timestamp = $"{DateTime.Now.ToString("ddd", CultureInfo.InvariantCulture)} {DateTime.Now.ToString("dd", CultureInfo.InvariantCulture)} {DateTime.Now.ToString("HH:mm:ss")} COT {DateTime.Now.ToString("yyyy")}";

			env.RecipientInfo = new RecipientInfo();
			env.RecipientInfo.CertificateInfo = new CertificateInfo();
			env.RecipientInfo.CertificateInfo.Issuer = achCert.Subject;
			env.RecipientInfo.CertificateInfo.Serial = achSerial.ToString();
			env.RecipientInfo.KeyEncryptionAlgorithm = "RSA/NONE/PKCS1Padding";
			env.RecipientInfo.EncryptedKey = encryptedKey;
			env.EncryptedContentInfo = new EncryptedContentInfo();
			env.EncryptedContentInfo.ContentType = "signedData";
			env.EncryptedContentInfo.ContentEncryptionAlgorithm = "AES/CBC/PKCS5padding";
			env.EncryptedContentInfo.EncryptedContent = contentEncrypt;

			String xmlEnvelope = XmlSerialize<Envelope>(env, envelopeConts);

			return xmlEnvelope;
		}

		/// <summary>
		/// Decifra con el algoritmo RSA Y Pkcs1
		/// </summary>
		/// <param name="rsaSecurityKey"></param>
		/// <param name="cipherText"></param>
		/// <returns></returns>
		public static byte[] DecryptRSA(RsaSecurityKey rsaSecurityKey, String cipherText)
		{
			RSA rsa = rsaSecurityKey.Rsa;

			try
			{
				byte[] encrypted = Convert.FromBase64String(cipherText);
				byte[] decrypted = rsa.Decrypt(encrypted, RSAEncryptionPadding.Pkcs1);
				String s = Convert.ToBase64String(decrypted);
				return decrypted;
			}
			catch (Exception e)
			{
				Log.AppendLine("Ocurrió una excepción al descifrar");
				Log.AppendLine(e.Message);
				Log.AppendLine(e.StackTrace);
			}
			return null;
		}

		/// <summary>
		/// Cifra con el algoritmo RSA Y Pkcs1
		/// </summary>
		/// <param name="rsaSecurityKey"></param>
		/// <param name="cipherText"></param>
		/// <returns></returns>
		public static byte[] EncryptRSA(RsaSecurityKey rsaSecurityKey, byte[] cipherText)
		{
			RSA rsa = rsaSecurityKey.Rsa;

			try
			{
				byte[] encrypted = cipherText;//Convert.FromBase64String(cipherText);
				byte[] decrypted = rsa.Encrypt(encrypted, RSAEncryptionPadding.Pkcs1);
				String s = Convert.ToBase64String(decrypted);
				return decrypted;
			}
			catch (Exception e)
			{
				Log.AppendLine("Ocurrió una excepción al cifrar");
				Log.AppendLine(e.Message);
				Log.AppendLine(e.StackTrace);
			}
			return null;
		}

		/// <summary>
		/// Cifra con el algoritmo AES /CBC/PKCS7
		/// </summary>
		/// <param name="encodedKey"></param>
		/// <param name="text"></param>
		/// <param name="iv"></param>
		/// <returns></returns>
		public static byte[] EncryptAES(byte[] encodedKey, byte[] text, byte[] iv)
		{
			using (AesManaged tdes = new AesManaged())
			{
				tdes.Key = encodedKey;
				tdes.Mode = CipherMode.CBC;
				tdes.Padding = PaddingMode.PKCS7;
				if (iv != null)
				{
					tdes.IV = iv;
				}
				ICryptoTransform crypt = tdes.CreateEncryptor();
				byte[] plain = text;
				byte[] cipher = crypt.TransformFinalBlock(plain, 0, plain.Length);
				//String encryptedText = Convert.ToBase64String(cipher);
				return cipher;
			}
		}

		public static byte[] EncryptAES(byte[] encodedKey, string plainText, byte[] iv)
		{
			byte[] encrypted;

			using (AesCryptoServiceProvider aes = new AesCryptoServiceProvider())
			{
				aes.Key = encodedKey;
				aes.IV = iv;
				aes.Mode = CipherMode.CBC;
				aes.Padding = PaddingMode.PKCS7;

				ICryptoTransform enc = aes.CreateEncryptor(aes.Key, aes.IV);

				using (MemoryStream ms = new MemoryStream())
				{
					using (CryptoStream cs = new CryptoStream(ms, enc, CryptoStreamMode.Write))
					{
						using (StreamWriter sw = new StreamWriter(cs))
						{
							sw.Write(plainText);
						}

						encrypted = ms.ToArray();
					}
				}
			}

			return encrypted;
		}

		/// <summary>
		/// Descifra con el algoritmo AES /CBC/PKCS7
		/// </summary>
		/// <param name="encryptedText"></param>
		/// <param name="key"></param>
		/// <param name="iv"></param>
		/// <returns></returns>
		public static string DecryptAES(String encryptedText, byte[] key, byte[] iv)
		{
			string decrypted = null;
			byte[] cipher = Convert.FromBase64String(encryptedText);

			using (AesCryptoServiceProvider aes = new AesCryptoServiceProvider())
			{
				aes.Key = key;
				aes.IV = iv;
				aes.Mode = CipherMode.CBC;
				aes.Padding = PaddingMode.PKCS7;

				ICryptoTransform dec = aes.CreateDecryptor(aes.Key, aes.IV);

				using (MemoryStream ms = new MemoryStream(cipher))
				{
					using (CryptoStream cs = new CryptoStream(ms, dec, CryptoStreamMode.Read))
					{
						using (StreamReader sr = new StreamReader(cs))
						{
							decrypted = sr.ReadToEnd();
						}
					}
				}
			}
			return decrypted;
		}

		/// <summary>
		/// Serializa en XML un objeto
		/// </summary>
		/// <typeparam name="T">Tipo del objeto</typeparam>
		/// <param name="value">Objeto que se va a serializar</param>
		/// <returns></returns>
		private static string XmlSerialize<T>(T value, String node)
		{
			XmlSerializer xsSubmit = new XmlSerializer(typeof(T));
			XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
			ns.Add("", "");
			String xml;
			using (StringWriter sww = new Utf8StringWriter())
			{
				XmlWriterSettings settings = new XmlWriterSettings();
				settings.Indent = true;
				using (XmlWriter writer = XmlWriter.Create(sww, settings))
				{
					writer.WriteDocType(node, null, node + ".dtd", null);
					xsSubmit.Serialize(writer, value, ns);
					xml = sww.ToString();
				}
			}

			return xml;
		}

		private class Utf8StringWriter : StringWriter
		{
			public override Encoding Encoding => Encoding.UTF8;
		}

		/// <summary>
		/// Agrega números aleatorioes a un BigInteger hasta completar la longitud en bytes
		/// </summary>
		/// <param name="integer"></param>
		/// <param name="length"></param>
		/// <returns></returns>
		public static BigInteger ConcatenateRandom(BigInteger integer, int length)
		{
			String value = integer.ToString();
			Random random = new Random();
			while (integer.GetByteCount() < length)
			{
				Int32 numberRandom = random.Next(0, 9);
				value += numberRandom.ToString();
				integer = BigInteger.Parse(value);
			}
			return integer;
		}

		public static Boolean ValidateCertificate(X509Certificate2 certificate)
		{
			Boolean isValid = false;
			//The certificate must not be expired
			DateTimeOffset today = DateTimeOffset.Now;
			isValid = (today >= certificate.NotBefore && today <= certificate.NotAfter);
			return isValid;
		}
	}
}