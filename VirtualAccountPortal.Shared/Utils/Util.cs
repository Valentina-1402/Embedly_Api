namespace VirtualAccountPortal.Shared.Utils
{
    public class Util
    {
        public static string Serializer(object obj)
        {
            JsonSerializerSettings options = new()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
            };
            return JsonConvert.SerializeObject(obj, options);
        }

        public static int GenerateSecureRandomNumber(int minValue, int maxValue)
        {
            using (RNGCryptoServiceProvider rngCsp = new RNGCryptoServiceProvider())
            {
                byte[] randomNumber = new byte[4];
                rngCsp.GetBytes(randomNumber);

                int value = BitConverter.ToInt32(randomNumber, 0);
                return Math.Abs(value % (maxValue - minValue + 1)) + minValue;
            }
        }
    }
}