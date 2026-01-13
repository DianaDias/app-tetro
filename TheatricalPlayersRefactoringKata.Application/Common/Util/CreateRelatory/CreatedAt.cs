using System.Globalization;
using System.Xml;
using TheatricalPlayersRefactoringKata.Application.Common.Util.Dto;

namespace TheatricalPlayersRefactoringKata.Application.Common.Util.CreateRelatory
{
    public class CreatedAt
    {
        public static string CreatedText(List<CalculateDto> calculated, string customer, int totalAmount, int volumeCredits)
        {
            var result = string.Format("Statement for {0} ", customer);
            CultureInfo cultureInfo = new CultureInfo("en-US");

            foreach (var item in calculated)
            {
                result += string.Format(cultureInfo, "  {0}: {1:C} ({2} seats)", item.PlayName, Convert.ToDecimal(item.ThisAmount / 100), item.Audience);
            }

            result += string.Format(cultureInfo, " Amount owed is {0:C}", Convert.ToDecimal(totalAmount / 100));
            result += string.Format(" You earned {0} credits", volumeCredits);

            return result;
        }

        public static void CreatedXML(List<CalculateDto> calculated, string customer, int totalAmount, int volumeCredits)
        {
            System.Xml.Serialization.XmlSerializer serializer = new System.Xml.Serialization.XmlSerializer(typeof(List<CalculateDto>));
            string path = "ExtratosXML/";
            path = Path.Combine(path, "Calculate-audience-by-" + customer + ".xml");


            using (TextWriter Write = new StreamWriter(path, true))
            {
                serializer.Serialize(Write, calculated);
                Write.Close();

                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(path);
                XmlElement newElement = xmlDoc.CreateElement("TotalAmount");
                newElement.InnerText = totalAmount.ToString(); 
                XmlElement newElementA = xmlDoc.CreateElement("TotalVolumeCredits");
                newElement.InnerText = volumeCredits.ToString();
                XmlNode r = xmlDoc.DocumentElement;
                r.AppendChild(newElement);
                r.AppendChild(newElementA);
                xmlDoc.Save(path);
            }
        }
    }
}
