using System;
using System.Collections.Generic;
using System.Text;

namespace TcpSocket.Shared.Encryption
{
    public interface IEncryptionService
    {
        byte[] Encrypt(string plainText);
        string Decrypt(byte[] encyptedText);
    }
}
