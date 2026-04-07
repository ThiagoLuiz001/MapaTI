using GestaoTI.Communication.Exceptions;
using GestaoTI.Domain.Entities;
using GestaoTI.Domain.Interfaces;
using GestaoTI.Exceptions;
using Microsoft.EntityFrameworkCore;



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

        public async Task DeleteAsync(Desktop entity)
        {
            try
            {
                if (!await ExistByEntityAsync(entity))
                    throw new NotFoundException(string.Format(ResExceptions.NOT_FOUND_ENTITY, "Desktops", entity.InternalCode));
                _db.Remove(entity);
                await _db.SaveChangesAsync();
            }
            catch(DbUpdateException ex)
            {
                throw new DbConCurrencyException(string.Format(ResExceptions.DB_ERROR, "Deletar", entity.Id, ex.Message));
            }
                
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
            }
            catch(DbUpdateException ex)
            {
                throw new DbConCurrencyException(string.Format(ResExceptions.DB_ERROR,"Deletar", nameof(_db.Desktops), ex.Message));
            }
        }

        public async Task<bool> ExistByEntityAsync(Desktop entity)
        {
            return await _db.Desktops.AnyAsync(x=> x.Id == entity.Id && x.InternalCode == entity.InternalCode);
        }

        public async Task<bool> ExistbyIdAsync(int id)
        {
            return await _db.Desktops.AnyAsync(x => x.Id == id);
        }

        public async Task<Desktop?> GetByCodeAsync(string code)
        {
            return await _db.Desktops.Include(x => x.User).FirstOrDefaultAsync(y => y.InternalCode == code);
        }

        public async Task<Desktop?> GetByIdAsync(int id)
        {
            return await _db.Desktops.Include(x=>x.User).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Desktop>?> GetRangeAsync()
        {
            return await _db.Desktops.Include(x=>x.User).Where(x => x.Active).ToListAsync(); 
        }

        public async Task UpdateAsync(Desktop entity)
        {
            var any = await ExistByEntityAsync(entity);
            if (!any)
                throw new NotFoundException(string.Format(ResExceptions.NOT_FOUND_ENTITY, nameof(_db.Desktops), entity.InternalCode));
            try
            {
                _db.Desktops.Update(entity);
                await _db.SaveChangesAsync();
            }
            catch(DbUpdateConcurrencyException ex)
            {
                throw new DbConCurrencyException(string.Format(ResExceptions.DB_ERROR, "Atualizar", nameof(_db.Desktops),ex.Message));
            }
            
        }
    }
}
