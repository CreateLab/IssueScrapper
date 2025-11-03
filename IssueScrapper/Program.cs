using System.Text;
using Octokit;

var client = new GitHubClient(new ProductHeaderValue("SimpleIssueFetcher"));

var owner = "AvaloniaCommunity";
var repo = "MessageBox.Avalonia";

var filePath = "issues.txt";
await using var writer = new StreamWriter(filePath, false, Encoding.UTF8);

var request = new RepositoryIssueRequest
{
    State = ItemStateFilter.Open
};
var options = new ApiOptions
{
    PageCount = 10,   
    PageSize = 30,
    StartPage = 1
};

var issues = await client.Issue.GetAllForRepository(owner, repo, request, options);

foreach (var issue in issues)
{
    await writer.WriteLineAsync($"#{issue.Number}: {issue.Title}");
    await writer.WriteLineAsync($"Автор: {issue.User.Login}");
    await writer.WriteLineAsync($"Ссылка: {issue.HtmlUrl}");
    await writer.WriteLineAsync($"Описание: {issue.Body}");
    await writer.WriteLineAsync("Комментарии:");

    var comments = await client.Issue.Comment.GetAllForIssue(owner, repo, issue.Number);
    if (comments.Count == 0)
    {
        await writer.WriteLineAsync("  (нет комментариев)");
    }
    else
    {
        foreach (var comment in comments)
        {
            await writer.WriteLineAsync($"   - {comment.User.Login}: {comment.Body}");
        }
    }

    await writer.WriteLineAsync(new string('-', 80));
    await writer.WriteLineAsync();
}

Console.WriteLine($"✅ Готово! Данные сохранены в файл {filePath}");