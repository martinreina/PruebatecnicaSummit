using System.Xml;
using System.Xml.Serialization;

namespace CryptoACHFile
{
	[XmlRoot(ElementName = "encryptedContentInfo")]
	public class EncryptedContentInfo
	{
		[XmlElement(ElementName = "contentType")]
		public string ContentType { get; set; }
		[XmlElement(ElementName = "contentEncryptionAlgorithm")]
		public string ContentEncryptionAlgorithm { get; set; }
		[XmlElement(ElementName = "encryptedContent")]
		public string EncryptedContent { get; set; }
	}


}
