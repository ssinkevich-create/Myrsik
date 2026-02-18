using Myrsik.Data.Models;
using Myrsik.Data.Context;
using Myrsik.Data.Interfaces;

namespace Myrsik.Data.Repositories
{
    public class ProductHistoryRepository : BaseRepository<ProductHistory>, IProductHistoryRepository 
    {
        public ProductHistoryRepository(DataContext context) : base(context)
        {

        }
    }
}
