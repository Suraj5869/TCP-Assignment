using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Text;
using TcpSocket.Shared.Encryption;

namespace TcpSocket.Shared.MessageStream
{
    public sealed class SecureMessageStream
    {
        private const int HeaderSize = 4;
        private const int MinMessageSize = 28;
        private const int MaxMessageSize = 64 * 1024;

        private readonly Stream _stream;
        private readonly IEncryptionService _encryptionService;

        public SecureMessageStream(
            Stream stream,
            IEncryptionService encryptionService)
        {
            _stream = stream;
            _encryptionService = encryptionService;
        }

        public async Task SendAsync(
            string message,
            CancellationToken cancellationToken = default)
        {
            byte[] encryptedData =
                _encryptionService.Encrypt(message);

            if (encryptedData.Length > MaxMessageSize)
            {
                throw new InvalidDataException(
                    "Message exceeds maximum allowed size.");
            }

            byte[] header = new byte[HeaderSize];

            BinaryPrimitives.WriteInt32BigEndian(
                header,
                encryptedData.Length);

            await _stream.WriteAsync(
                header,
                cancellationToken);

            await _stream.WriteAsync(
                encryptedData,
                cancellationToken);

            await _stream.FlushAsync(cancellationToken);
        }

        public async Task<string?> ReceiveAsync(
            CancellationToken cancellationToken = default)
        {
            byte[] header = new byte[HeaderSize];

            int bytesRead = await _stream.ReadAsync(
                header.AsMemory(),
                cancellationToken);

            if (bytesRead == 0)
            {
                return null;
            }

            if (bytesRead < HeaderSize)
            {
                await _stream.ReadExactlyAsync(
                    header.AsMemory(bytesRead),
                    cancellationToken);
            }

            int messageLength =
                BinaryPrimitives.ReadInt32BigEndian(header);

            if (messageLength < MinMessageSize ||
                messageLength > MaxMessageSize)
            {
                throw new InvalidDataException(
                    "Invalid encrypted message length.");
            }

            byte[] encryptedData =
                new byte[messageLength];

            await _stream.ReadExactlyAsync(
                encryptedData.AsMemory(),
                cancellationToken);

            return _encryptionService.Decrypt(encryptedData);
        }
    }
}
