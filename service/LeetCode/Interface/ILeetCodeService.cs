using Model.LeetCode;

namespace Service.LeetCode.Interface;

public interface ILeetCodeService
{
    Task<AcceptedSubmissionResponse?> GetAcceptedSubmissionsAsync();
}