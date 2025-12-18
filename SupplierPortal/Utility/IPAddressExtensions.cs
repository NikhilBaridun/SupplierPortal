using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;

namespace SupplierPortal.Utility
{
    public static class IPAddressExtensions
    {
        public static uint ToUInt32(this IPAddress ipAddress)
        {
            byte[] bytes = ipAddress.GetAddressBytes();
            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(bytes);
            }
            return BitConverter.ToUInt32(bytes, 0);
        }

        public static bool IsIpInRange(string ipAddress, string startIp, string endIp)
        {
            IPAddress ip = IPAddress.Parse(ipAddress);
            IPAddress start = IPAddress.Parse(startIp);
            IPAddress end = IPAddress.Parse(endIp);

            uint ipUInt = ip.ToUInt32();
            uint startUInt = start.ToUInt32();
            uint endUInt = end.ToUInt32();

            return ipUInt >= startUInt && ipUInt <= endUInt;
        }
    }
}