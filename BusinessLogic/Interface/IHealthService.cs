namespace BusinessLogic.Interface
{

    public interface IHealthService
    {
        public Task<bool> CheckDatabaseConnectionAsync();

    }

}
