using Entities;
using System.Threading;
using System.Threading.Tasks;

namespace Services
{
    public interface ILogService
    {
        Task RequestLog(string requestId, string userName, string serviceId, string requestTypeId, string reguestJson, string iP, CancellationToken cancellationToken);
        Task ResponseLog(string requestId, string responseJson, bool isException, CancellationToken cancellationToken);
        
    }
}