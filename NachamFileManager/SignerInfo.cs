using System.Xml;
using System.Xml.Serialization;

namespace CryptoACHFile
{
	[XmlRoot(ElementName = "signerInfo")]
	public class SignerInfo
	{
		[XmlElement(ElementName = "signatureAlgorithm")]
		public string SignatureAlgorithm { get; set; }
		[XmlElement(ElementName = "certificateInfo")]
		public CertificateInfo CertificateInfo { get; set; }
		[XmlElement(ElementName = "certificate")]
		public string Certificate { get; set; }
	}


}
