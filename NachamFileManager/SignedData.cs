using System.Xml;
using System.Xml.Serialization;

namespace CryptoACHFile
{
	[XmlRoot(ElementName = "signedData")]
	public class SignedData
	{
		[XmlElement(ElementName = "version")]
		public string Version { get; set; }
		[XmlElement(ElementName = "signerInfo")]
		public SignerInfo SignerInfo { get; set; }
		[XmlElement(ElementName = "contentInfo")]
		public string ContentInfo { get; set; }
		[XmlElement(ElementName = "encryptedDigest")]
		public string EncryptedDigest { get; set; }
	}


}
