using System;
using System.Net.NetworkInformation;
using System.Threading.Tasks;

namespace AIES.Monitor.Services
{
    public class PingService
    {
        private readonly int _timeoutMs;
        
        public PingService(int timeoutMs = 4000) // 4 segundos de timeout
        {
            _timeoutMs = timeoutMs;
        }

        public async Task<(bool success, int responseTime)> PingAsync(string ipAddress)
        {
            try
            {
                using var ping = new Ping();
                var reply = await ping.SendPingAsync(ipAddress, _timeoutMs);
                
                return reply.Status == IPStatus.Success 
                    ? (true, (int)reply.RoundtripTime) 
                    : (false, -1);
            }
            catch (Exception)
            {
                return (false, -1);
            }
        }
    }
}