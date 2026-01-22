using Model.Github;

public interface IGitHubService
{
    Task<List<Repo>> GetUserReposAsync();
}