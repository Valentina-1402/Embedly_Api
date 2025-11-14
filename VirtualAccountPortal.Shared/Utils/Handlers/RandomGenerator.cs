namespace VirtualAccountPortal.Shared.Utils.Handlers
{
    public class RandomGenerator
    {
        public static string Numeric(int length)
        {
            var randomDigits = new System.Text.StringBuilder().Insert(0, "0123456789", length).ToString().ToCharArray();
            return string.Join("", randomDigits.OrderBy(o => Guid.NewGuid()).Take(length));
        }

        public static string AlphaNumeric(int length)
        {
            var random = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public static string RandomNumericString(int length)
        {
            var randomDigits = new System.Text.StringBuilder().Insert(0, "0123456789", length).ToString().ToCharArray();
            return string.Join("", randomDigits.OrderBy(o => Guid.NewGuid()).Take(length));
        }

        public static string RandomAlphaNumeric(int length)
        {
            var random = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public static string TransactionCode()
        {
            return "232" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }

        public static string PaymentReference()
        {
            return DateTime.Now.ToString("yyMMddHHmmss") + RandomNumericString(11);
        }
    }
}