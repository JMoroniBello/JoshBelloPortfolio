using Model.Github;
using Model.LeetCode;
using Service.LeetCode.Interface;
using Service.S3;
using System.Data.Common;
using System.Net.Http.Json;

namespace service.LeetCode;

internal class LeetCodeService(S3DataService s3DataService) : ILeetCodeService
{
    private readonly S3DataService _s3DataService = s3DataService;

    public async Task<AcceptedSubmissionResponse?> GetAcceptedSubmissionsAsync()
    {
        return await _s3DataService.GetDataAsync<AcceptedSubmissionResponse>("leetcode.json");
    }

}


