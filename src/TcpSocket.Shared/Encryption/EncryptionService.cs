using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace TcpSocket.Shared.Encryption
{
    public sealed class EncryptionService : IEncryptionService
    {
        private const int KeySize = 32; // 256 bits
        private const int TagSize = 16; // 128 bits
        private const int NonceSize = 12; // 96 bits

        private readonly byte[] _key;

        public EncryptionService(byte[] key)
        {
            ArgumentNullException.ThrowIfNull(key);

            if(key.Length != KeySize)
            {
                throw new ArgumentException($"Key must be {KeySize} bytes long.", nameof(key));
            }
            _key = (byte[])key.Clone();
        }

        public byte[] Encrypt(string plainText)
        {
            ArgumentNullException.ThrowIfNull(plainText);
            byte[] nonce = RandomNumberGenerator.GetBytes(NonceSize);
            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
            byte[] cipherBytes = new byte[plainBytes.Length];
            byte[] tag = new byte[TagSize];
            using (var aesGcm = new AesGcm(_key, TagSize))
            {
                aesGcm.Encrypt(nonce, plainBytes, cipherBytes, tag);
            }
            byte[] result = new byte[NonceSize + TagSize + cipherBytes.Length];
            Buffer.BlockCopy(nonce, 0, result, 0, NonceSize);
            Buffer.BlockCopy(tag, 0, result, NonceSize, TagSize);
            Buffer.BlockCopy(cipherBytes, 0, result, NonceSize + TagSize, cipherBytes.Length);
            return result;
        }

        public string Decrypt(byte[] encryptedText)
        {
            ArgumentNullException.ThrowIfNull(encryptedText);
            if (encryptedText.Length < NonceSize + TagSize)
            {
                throw new ArgumentException("Invalid encrypted text length.");
            }
            byte[] nonce = new byte[NonceSize];
            byte[] tag = new byte[TagSize];
            byte[] cipherBytes = new byte[encryptedText.Length - NonceSize - TagSize];
            byte[] plainBytes = new byte[cipherBytes.Length];
            
            Buffer.BlockCopy(encryptedText, 0, nonce, 0, NonceSize);
            Buffer.BlockCopy(encryptedText, NonceSize, tag, 0, TagSize);
            Buffer.BlockCopy(encryptedText, NonceSize + TagSize, cipherBytes, 0, cipherBytes.Length);

            using (var aesGcm = new AesGcm(_key, TagSize))
            {
                aesGcm.Decrypt(nonce, cipherBytes, tag, plainBytes);
            }
            return Encoding.UTF8.GetString(plainBytes);
        }
    }
}
