using System.Xml;
using System.Xml.Serialization;

namespace CryptoACHFile
{
	[XmlRoot(ElementName = "recipientInfo")]
	public class RecipientInfo
	{
		[XmlElement(ElementName = "certificateInfo")]
		public CertificateInfo CertificateInfo { get; set; }
		[XmlElement(ElementName = "keyEncryptionAlgorithm")]
		public string KeyEncryptionAlgorithm { get; set; }
		[XmlElement(ElementName = "encryptedKey")]
		public string EncryptedKey { get; set; }
	}


}
