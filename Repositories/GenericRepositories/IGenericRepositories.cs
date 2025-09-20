namespace portfolioAPI.Repositories.GenericRepositories
{
    public interface IGenericRepositories
    {
        Task<T> GetbyID<T>(int id) where T : class;
    }
}
