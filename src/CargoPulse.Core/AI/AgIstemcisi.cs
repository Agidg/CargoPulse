using System.Net;
using System.Net.Sockets;

namespace CargoPulse.Core.AI;

/// <summary>Yapay zeka istekleri için HttpClient kurar.</summary>
public static class AgIstemcisi
{
    /// <summary>
    /// Önce IPv4 dener. IPv6'nın yarım çalıştığı ağlarda .NET, IPv6 adreslerini sırayla beklediği için
    /// istek zaman aşımına uğrayabilir; tarayıcılar iki yolu birlikte denediğinden bu sorunu yaşamaz.
    /// </summary>
    public static HttpClient Olustur()
    {
        var isleyici = new SocketsHttpHandler
        {
            PooledConnectionLifetime = TimeSpan.FromMinutes(5),
            ConnectCallback = async (baglam, iptal) =>
            {
                IPAddress[] adresler = await Dns.GetHostAddressesAsync(baglam.DnsEndPoint.Host, iptal);
                IPAddress[] sirali = adresler.OrderBy(a => a.AddressFamily == AddressFamily.InterNetworkV6).ToArray();

                var soket = new Socket(SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
                try
                {
                    await soket.ConnectAsync(sirali, baglam.DnsEndPoint.Port, iptal);
                    return new NetworkStream(soket, ownsSocket: true);
                }
                catch
                {
                    soket.Dispose();
                    throw;
                }
            }
        };
        return new HttpClient(isleyici) { Timeout = TimeSpan.FromSeconds(90) };
    }
}
