using System;
using System.Collections.Generic;
using System.Text;
using TcpSocket.Server.Data;

namespace TcpSocket.Server.Services
{
    public class RequestService
    {
        public int? GetResponseCount(string? request)
        {
            if (string.IsNullOrEmpty(request)){
                return null;
            }
            
            string[] parts = request.Split('-', 2);

            if(parts.Length != 2)
            {
                return null;
            }

            string parentKey = parts[0];
            string childKey = parts[1];

            if(!ServerCollection.Data.TryGetValue(parentKey, out var subset))
            {
                return null;
            }

            if (!subset.TryGetValue(childKey, out var value))
            {
                return null;
            }
            
            return value;
        }
    }
}
