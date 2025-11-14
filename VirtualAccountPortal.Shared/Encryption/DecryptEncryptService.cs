using VirtualAccountPortal.Shared.Exceptions;

namespace VirtualAccountPortal.Shared.Encryption
{
    public class DecryptEncryptService : IDecryptEncryptService
    {
        private readonly AppSettings _appSettings;

        public DecryptEncryptService(IOptions<AppSettings> option)
        {
            _appSettings = option.Value;
        }

        public string Encrypt(string plain)
        {
            try
            {
                string iv = _appSettings.AESIv;
                string secretKey = _appSettings.AESsecretkey;
                using (Aes myAes = Aes.Create())
                {
                    myAes.Key = Encoding.UTF8.GetBytes(secretKey);
                    myAes.IV = Encoding.UTF8.GetBytes(iv);

                    // Encrypt the string to an array of bytes.
                    byte[] encrypted = EncryptStringToBytes_Aes(plain, myAes.Key, myAes.IV);

                    string ciphertext = ByteArrayToString(encrypted);

                    return ciphertext;
                }
            }
            catch (CustomException ex)
            {
                throw ex;
            }
        }

        private static string ByteArrayToString(byte[] ba)
        {
            StringBuilder hex = new StringBuilder(ba.Length * 2);
            foreach (byte b in ba) hex.AppendFormat("{0:x2}", b); return hex.ToString();
        }

        private static byte[] EncryptStringToBytes_Aes(string plainText, byte[] Key, byte[] IV)
        {             // Check arguments.
            if (plainText == null || plainText.Length <= 0)
                throw new ArgumentNullException("plainText");
            if (Key == null || Key.Length <= 0)
                throw new ArgumentNullException("Key");
            if (IV == null || IV.Length <= 0)
                throw new ArgumentNullException("IV");
            byte[] encrypted;
            // with the specified key and IV.
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Key;
                aesAlg.IV = IV;
                // Create an encryptor to perform the stream transform.
                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);
                // Create the streams used for encryption.
                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            //Write all data to the stream.
                            swEncrypt.Write(plainText);
                        }
                        encrypted = msEncrypt.ToArray();
                    }
                }
            }
            // Return the encrypted bytes from the memory stream.
            return encrypted;
        }

        public string Decrypt(string ciphertext)
        {
            try
            {  // Create a new instance of the Aes
                // class.  This generates a new key and initialization
                // vector (IV).

                string iv = _appSettings.AESIv;
                string secretKey = _appSettings.AESsecretkey;
                using (Aes myAes = Aes.Create())
                {
                    myAes.Key = Encoding.UTF8.GetBytes(secretKey);
                    myAes.IV = Encoding.UTF8.GetBytes(iv);

                    // Decrypt the bytes to a string.
                    string roundtrip = DecryptStringFromBytes_Aes(ciphertext, myAes.Key, myAes.IV);
                    return roundtrip;
                }
            }
            catch (CustomException ex)
            {
                throw ex;
            }
        }

        private static string DecryptStringFromBytes_Aes(string cipherText, byte[] Key, byte[] IV)
        {             // Check arguments.
            if (cipherText == null || cipherText.Length <= 0)
                throw new ArgumentNullException("cipherText");
            if (Key == null || Key.Length <= 0)
                throw new ArgumentNullException("Key");
            if (IV == null || IV.Length <= 0)
                throw new ArgumentNullException("IV");

            // Declare the string used to hold
            // the decrypted text.
            string plaintext = null;

            // Create an Aes object
            // with the specified key and IV.
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Key;
                aesAlg.IV = IV;
                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);
                byte[] cipherbytes = HexadecimalStringToByteArray(cipherText);

                // Create the streams used for decryption.
                using (MemoryStream msDecrypt = new MemoryStream(cipherbytes))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {
                            // Read the decrypted bytes from the decrypting stream
                            // and place them in a string.
                            plaintext = srDecrypt.ReadToEnd();
                        }
                    }
                }
            }

            return plaintext;
        }

        private static byte[] HexadecimalStringToByteArray(string input)
        {
            var outputLength = input.Length / 2;
            var output = new byte[outputLength];
            using (var sr = new StringReader(input))
            {
                for (var i = 0; i < outputLength; i++)
                    output[i] = Convert.ToByte(new string(new char[2] { (char)sr.Read(), (char)sr.Read() }), 16);
            }
            return output;
        }

        public TResponse DecryptPayloadToModel<TResponse>(string model)
        {
            var content = JsonConvert.DeserializeObject(Decrypt(model)).ToString();
            return JsonConvert.DeserializeObject<TResponse>(content.Replace(@"\", string.Empty));
        }
    }
}