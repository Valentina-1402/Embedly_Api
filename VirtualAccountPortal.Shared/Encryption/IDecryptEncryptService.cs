namespace VirtualAccountPortal.Shared.Encryption
{
    public interface IDecryptEncryptService
    {
        string Encrypt(string plaintext);

        string Decrypt(string ciphertext);

        TResponse DecryptPayloadToModel<TResponse>(string model);
    }
}