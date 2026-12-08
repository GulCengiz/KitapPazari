namespace KitapPazari.UnitOfWorkPattern
{
    public interface IUnitOfWork
    {
        // Bekleyen tüm değişiklikleri veritabanına kaydeder
        Task<int> CompleteAsync();
    }
}