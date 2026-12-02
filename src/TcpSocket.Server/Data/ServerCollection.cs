using System;
using System.Collections.Generic;
using System.Text;

namespace TcpSocket.Server.Data
{
    public class ServerCollection
    {
        public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, int>> Data { get; } =
            new Dictionary<string, IReadOnlyDictionary<string, int>>
            {
                ["SetA"] = new Dictionary<string, int>
                {
                    ["One"] = 1,
                    ["Two"] = 2
                },
                ["SetB"] = new Dictionary<string, int>
                {
                    ["Three"] = 3,
                    ["Four"] = 4
                },
                ["SetC"] = new Dictionary<string, int>
                {
                    ["Five"] = 5,
                    ["Six"] = 6
                },
                ["SetD"] = new Dictionary<string, int>
                {
                    ["Seven"] = 7,
                    ["Eight"] = 8
                },
                ["SetE"] = new Dictionary<string, int>
                {
                    ["Nine"] = 9,
                    ["Ten"] = 10
                }
            };
    }
}
