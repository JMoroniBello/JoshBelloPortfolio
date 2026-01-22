using Model.Github;
using Model.LeetCode;
using Service.S3;
using System.Net.Http.Json;

internal class GitHubService(S3DataService s3DataService) : IGitHubService
{

    private readonly S3DataService _s3DataService = s3DataService;
    public async Task<List<Repo>> GetUserReposAsync()
    {
        return await _s3DataService.GetDataAsync<List<Repo>>("github.json") ?? new List<Repo>();

    }
}


