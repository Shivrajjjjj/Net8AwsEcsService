using Net8Aws.MergeHandler.Models;
using Net8Aws.MergeHandler.Services;
using Amazon.CodeCommit;

var builder = WebApplication.CreateBuilder(args);

// Env vars for repo/branches
var repoName = builder.Configuration["RepoName"] ?? "Net8Aws";
var devBranch = builder.Configuration["DevBranch"] ?? "dev";
var stagingBranch = builder.Configuration["StagingBranch"] ?? "staging";
var mainBranch = builder.Configuration["MainBranch"] ?? "main";

// AWS SDK
builder.Services.AddAWSService<IAmazonCodeCommit>();

// Custom services
builder.Services.AddScoped(sp => new BranchMergeService(
    sp.GetRequiredService<IAmazonCodeCommit>(),
    repoName, devBranch, stagingBranch, mainBranch));
builder.Services.AddScoped<TestRunnerService>();

var app = builder.Build();

app.MapPost("/pipeline-event", async (PipelineEvent evt, BranchMergeService mergeSvc, TestRunnerService testSvc) =>
{
    if (!string.Equals(evt.Status, "SUCCEEDED", StringComparison.OrdinalIgnoreCase))
        return Results.BadRequest("Pipeline not successful.");

    var testsPassed = await testSvc.RunTestsAsync(evt.Branch);
    if (!testsPassed)
        return Results.BadRequest($"Tests failed for branch {evt.Branch}");

    await mergeSvc.MergeAsync(evt.Branch);
    return Results.Ok($"Merged {evt.Branch}");
});

app.Run();