using OfficeOpenXml;

namespace VirtualAccountPortal.Shared.Helpers
{
    public class Base64Helper
    {
        public static string ConvertListToBase64<T>(List<T> objects)
        {
            if (objects == null || objects.Count == 0)
            {
                return null; // Or throw an exception, depending on your use case
            }

            try
            {
                // Serialize the list to JSON
                string json = JsonConvert.SerializeObject(objects);

                // Convert the JSON string to bytes
                byte[] bytes = Encoding.UTF8.GetBytes(json);

                // Encode the bytes to Base64
                string base64String = Convert.ToBase64String(bytes);

                return base64String;
            }
            catch (Exception ex)
            {
                // Handle serialization or encoding errors
                Console.WriteLine($"Error converting list to Base64: {ex.Message}");
                return null;
            }
        }

        public static byte[] ConvertBase64ToExcel(string base64String)
        {
            try
            {
                byte[] bytes = Convert.FromBase64String(base64String);

                using (MemoryStream stream = new(bytes))
                using (ExcelPackage package = new(stream))
                {
                    return package.GetAsByteArray();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return null;
            }
        }
    }
}