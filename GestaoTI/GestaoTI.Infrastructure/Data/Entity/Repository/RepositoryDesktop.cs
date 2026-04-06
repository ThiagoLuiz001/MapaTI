using GestaoTI.Communication.Exceptions;
using GestaoTI.Domain.Entities;
using GestaoTI.Domain.Interfaces;
using GestaoTI.Exceptions;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;


namespace GestaoTI.Infrastructure.Data.Entity.Repository
{
    public class RepositoryDesktop : IRepository<Desktop>
    {
        private readonly GestaoDbContext _db;

        public RepositoryDesktop(GestaoDbContext context) => _db = context;

        public async Task CreateAsync(Desktop entity)
        {
            _db.Desktops.Add(entity);
            await _db.SaveChangesAsync();
        }

        public Task DeleteAsync(Desktop entity)
        {
            throw new NotImplementedException();
        }

        public async Task DeletebyIdAsync(int id)
        {
            try
            {
                var obj = await _db.Desktops.FirstOrDefaultAsync(x => x.Id == id);
                if (obj == null)
                    throw new NotFoundException(string.Format(ResExceptions.NOT_FOUND_ID, "Desktop",id));
                _db.Desktops.Remove(obj);
                await _db.SaveChangesAsync();
            }catch(DbUpdateException ex)
            {
                throw new DbConCurrencyException(string.Format(ResExceptions.DB_ERROR,"Deletar", nameof(_db.Desktops), ex));
            }
        }

        /// <summary>
        /// Não há implementação para esse metodo nessa função
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Task<Desktop?> GetByCodeAsync(string code)
        {
            throw new NotImplementedException();
        }

        public async Task<Desktop?> GetByIdAsync(int id)
        {
            return await _db.Desktops.Include(x=>x.User).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Desktop>?> GetRangeAsync()
        {
            return await _db.Desktops.Include(x=>x.User).ToListAsync(); 
        }

        public Task UpdateAsync(Desktop entity)
        {
            throw new NotImplementedException();
        }
    }
}
