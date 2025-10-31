using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SistemaVenta.DAL.Repositories.Contracts;
using SistemaVenta.DAL.DBContext;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace SistemaVenta.DAL.Repositories
{
    public class GenericRepository<TModel> : IGenericRepository<TModel> where TModel : class
    {
        private readonly DbContext _dbContext;

        public GenericRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<IQueryable<TModel>> Consult(Expression<Func<TModel, bool>> filter = null)
        {
            throw new NotImplementedException();
        }

        public Task<TModel> Create(TModel model)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Delete(TModel model)
        {
            throw new NotImplementedException();
        }

        public Task<TModel> Get(Expression<Func<TModel, bool>> filter)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Update(TModel model)
        {
            throw new NotImplementedException();
        }
    }
}
