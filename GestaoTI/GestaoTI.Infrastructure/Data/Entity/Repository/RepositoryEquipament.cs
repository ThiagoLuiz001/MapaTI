using GestaoTI.Domain.Entities;
using GestaoTI.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestaoTI.Infrastructure.Data.Entity.Repository
{
    public class RepositoryEquipament : IRepository<Equipament>
    {
        private readonly GestaoDbContext _db;

        public RepositoryEquipament(GestaoDbContext db) => _db = db;

        public async Task CreateAsync(Equipament entity)
        {
            _db.Equipaments.Add(entity);
            await _db.SaveChangesAsync();
        }

        public Task DeleteAsync(Equipament entity)
        {
            throw new NotImplementedException();
        }

        public Task DeletebyIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExistByEntityAsync(Equipament entity)
        {
            return await _db.Equipaments.AnyAsync(x=> x.Id == entity.Id && x.InternalCode == entity.InternalCode);
        }

        public async Task<bool> ExistbyIdAsync(int id)
        {
            return await _db.Equipaments.AnyAsync(x=> x.Id.Equals(id));
        }

        public async Task<Equipament?> GetByCodeAsync(string code)
        {
            return await _db.Equipaments.FirstOrDefaultAsync(x=> x.InternalCode.Equals(code));
        }

        public async Task<Equipament?> GetByIdAsync(int id)
        {
            return await _db.Equipaments.FirstOrDefaultAsync(x=> x.Id==id);
        }

        public async Task<List<Equipament>?> GetRangeAsync()
        {
            return await _db.Equipaments.Where(x=> x.Active).ToListAsync();
        }

        public Task UpdateAsync(Equipament entity)
        {
            throw new NotImplementedException();
        }
    }
}
