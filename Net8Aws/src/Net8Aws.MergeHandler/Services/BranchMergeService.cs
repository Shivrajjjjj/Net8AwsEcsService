using Amazon.CodeCommit;
using Amazon.CodeCommit.Model;

namespace Net8Aws.MergeHandler.Services;

public class BranchMergeService
{
    private readonly IAmazonCodeCommit _codeCommit;
    private readonly string _repoName;
    private readonly string _dev;
    private readonly string _staging;
    private readonly string _main;

    public BranchMergeService(IAmazonCodeCommit codeCommit, string repoName, string dev, string staging, string main)
    {
        _codeCommit = codeCommit;
        _repoName = repoName;
        _dev = dev;
        _staging = staging;
        _main = main;
    }

    public async Task MergeAsync(string sourceBranch)
    {
        var destinationBranch = sourceBranch switch
        {
            var s when s.Equals(_dev, StringComparison.OrdinalIgnoreCase) => _staging,
            var s when s.Equals(_staging, StringComparison.OrdinalIgnoreCase) => _main,
            _ => throw new InvalidOperationException($"Unsupported source branch '{sourceBranch}'")
        };

        var src = await _codeCommit.GetBranchAsync(new GetBranchRequest
        {
            RepositoryName = _repoName,
            BranchName = sourceBranch
        });

        var dest = await _codeCommit.GetBranchAsync(new GetBranchRequest
        {
            RepositoryName = _repoName,
            BranchName = destinationBranch
        });

        try
        {
            await _codeCommit.MergeBranchesByFastForwardAsync(new MergeBranchesByFastForwardRequest
            {
                RepositoryName = _repoName,
                SourceCommitSpecifier = src.Branch.CommitId,
                DestinationCommitSpecifier = dest.Branch.CommitId,
                TargetBranch = destinationBranch
            });
        }
        catch (Exception)
        {
            await _codeCommit.MergeBranchesByThreeWayAsync(new MergeBranchesByThreeWayRequest
            {
                RepositoryName = _repoName,
                SourceCommitSpecifier = src.Branch.CommitId,
                DestinationCommitSpecifier = dest.Branch.CommitId,
                TargetBranch = destinationBranch,
                AuthorName = "ci-bot",
                CommitMessage = $"Auto-merge {sourceBranch} -> {destinationBranch}"
            });
        }
    }
}