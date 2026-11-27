using ShopApp.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Core.Interfaces
{
    public interface ILogRepository
    {
        Task<IEnumerable<Log>> GetAllLogsAsync(DateTime? from = null, DateTime? to = null);
        Task AddLogAsync(Log log);
        Task<Log?> GetLogByIdAsync(int logId);
    }
}
