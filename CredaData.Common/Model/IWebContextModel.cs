using System.Net;

namespace CredaData.Common.Model
{
    public interface IWebContextModel
    {
        string ApiBaseUrl { get; }
        string DeviceUniqueId { get; }
        string AuthApiKey { get; }
        CookieContainer CookieContainer { get; }
    }
}
