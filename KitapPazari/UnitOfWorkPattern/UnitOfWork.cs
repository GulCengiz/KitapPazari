using KitapPazari.Data;

namespace KitapPazari.UnitOfWorkPattern
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly KitapPazariDbContext _context;

        public UnitOfWork(KitapPazariDbContext context)
        {
            _context = context;
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}