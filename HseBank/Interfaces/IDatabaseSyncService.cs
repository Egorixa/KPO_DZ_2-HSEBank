namespace HseBank.Interfaces
{
    public interface IDatabaseSyncService
    {
        Task SyncAsync(ICacheManager cache);
    }
}
