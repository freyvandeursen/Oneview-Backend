namespace DataAccess.Interface
{

  public interface IS3Repository
  {
    Task<List<string>> ListObjectsAsync();
  }

}