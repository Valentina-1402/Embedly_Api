using EwService;
using System.Data;

namespace VirtualAccountPortal.Shared.Services.ArrayOfXElementService
{
    public class ArrayOfXElementToDataSet
    {
        public DataSet ToDataSet(ArrayOfXElement arrayOfXElement)
        {
            var strSchema = arrayOfXElement.Nodes[0].ToString();
            var strData = arrayOfXElement.Nodes[1].ToString();
            var strXml = "<?xml version=\"1.0\" encoding=\"utf-8\" ?>\n\t<DataSet>";
            strXml += strSchema + strData;
            strXml += "</DataSet>";

            DataSet ds = new DataSet("TestDataSet");
            ds.ReadXml(new MemoryStream(Encoding.UTF8.GetBytes(strXml)));

            return ds;
        }

        public static string EscapeXMLValue(string xmlString)
        {
            return xmlString.Replace("&", "&amp;");
        }
    }
}