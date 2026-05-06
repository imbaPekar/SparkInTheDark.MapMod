using System.Text;
using System.Xml;
using System.Xml.Serialization;

public static class Serializer
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class NonSerialized : XmlIgnoreAttribute
    {
    }

    public const string Extension = "xml";

    private static readonly XmlSerializerNamespaces EmptyNamespaces = new();
    static Serializer()
    {
        EmptyNamespaces.Add("", "");
    }

    private static readonly XmlWriterSettings Settings = new()
    {
        Encoding = Encoding.UTF8,
        Indent = true,
        OmitXmlDeclaration = true
    };

    public static void Save<TType>(TType obj, string path)
        where TType : class
    {
        XmlSerializer serializer = new XmlSerializer(typeof(TType));
        using (XmlWriter writer = XmlWriter.Create(path, Settings))
        {
            serializer.Serialize(writer, obj, EmptyNamespaces);
        }
    }

    public static TType Load<TType>(string path) 
        where TType : class
    {
        if (!File.Exists(path))
            return null;

        XmlSerializer serializer = new XmlSerializer(typeof(TType));
        using (StreamReader reader = new(path))
        {
            return (TType)serializer.Deserialize(reader);
        }
    }
}