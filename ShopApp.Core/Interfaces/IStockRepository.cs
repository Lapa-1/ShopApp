using ShopApp.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Core.Interfaces
{
    public interface IStockRepository
    {
        Task<Stock?> GetStockByProductIdAsync(int productId);
        Task UpdateStockAsync(Stock stock);
    }
}
