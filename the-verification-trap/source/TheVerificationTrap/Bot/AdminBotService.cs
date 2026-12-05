using Microsoft.Playwright;
using TheVerificationTrap.Data;

namespace TheVerificationTrap.Bot;

public class AdminBotService : BackgroundService
{
    private readonly AdminBotQueue queue;
    private readonly LabDataStore store;
    private readonly IConfiguration config;

    private IPlaywright? playwright;
    private IBrowser? browser;
    private IBrowserContext? context;

    public AdminBotService(AdminBotQueue queue, LabDataStore store, IConfiguration config)
    {
        this.queue = queue;
        this.store = store;
        this.config = config;
    }

    private string BaseUrl => (config["Lab:BaseUrl"] ?? "http://localhost:5023").TrimEnd('/');

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await foreach (var reportId in queue.Reader.ReadAllAsync(stoppingToken))
            {
                try
                {
                    await ProcessReportAsync(reportId, stoppingToken);
                }
                catch (Exception ex)
                {
                    store.AddBotLog("Admin bot error while reviewing report #" + reportId + ": " + ex.Message);
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    private async Task EnsureSessionAsync()
    {
        if (context != null) return;

        playwright ??= await Playwright.CreateAsync();
        browser ??= await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Channel = "chrome",
            Headless = true
        });

        context = await browser.NewContextAsync();

        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(30000);

        store.AddBotLog("Administrator browser started.");

        await page.GotoAsync(BaseUrl + "/login.html", new PageGotoOptions { WaitUntil = WaitUntilState.DOMContentLoaded });
        await page.FillAsync("#email", config["Lab:AdminEmail"] ?? "admin@awarex.test");
        await page.FillAsync("#password", config["Lab:AdminPassword"] ?? "Bot-Local-Only-2026!");
        await page.ClickAsync("#login-form button[type=submit]");
        await page.WaitForURLAsync("**/dashboard.html", new PageWaitForURLOptions { Timeout = 20000 });
        await page.CloseAsync();

        store.AddBotLog("Administrator signed in.");
    }

    private async Task ProcessReportAsync(int reportId, CancellationToken ct)
    {
        await Task.Delay(1500, ct);
        await EnsureSessionAsync();

        int threadId;
        int ownerId;
        string status;

        lock (store.Gate)
        {
            var report = store.Reports.FirstOrDefault(r => r.Id == reportId);
            if (report == null)
            {
                store.AddBotLog("Admin bot skipped report #" + reportId + ": not found.");
                return;
            }
            if (report.Status != "Pending")
            {
                store.AddBotLog("Admin bot skipped report #" + reportId + ": already " + report.Status + ".");
                return;
            }
            threadId = report.ThreadId;
            var thread = store.Threads.FirstOrDefault(t => t.Id == threadId);
            if (thread == null)
            {
                store.AddBotLog("Admin bot skipped report #" + reportId + ": thread missing.");
                return;
            }
            ownerId = thread.UserId;
            status = report.Status;
        }

        if (context == null) return;

        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(30000);
        try
        {
            store.AddBotLog("Admin bot opened the reports dashboard.");

            await page.GotoAsync(BaseUrl + "/admin-reports.html", new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
            if (!page.Url.Contains("admin-reports.html"))
            {
                store.AddBotLog("Admin bot could not load the reports dashboard.");
                return;
            }

            store.AddBotLog("Admin bot selected report #" + reportId + " (thread #" + threadId + ").");
            await page.GotoAsync(BaseUrl + "/profile.html?uid=" + ownerId, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });

            var visitMs = int.TryParse(config["Lab:BotVisitDelayMs"], out var ms) ? ms : 7000;
            store.AddBotLog("Admin bot is reviewing the profile of user #" + ownerId + ".");
            await Task.Delay(visitMs, ct);
            await page.WaitForTimeoutAsync(500);

            await page.GotoAsync(BaseUrl + "/admin-reports.html", new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
            await page.EvaluateAsync(
                "async (id) => { await fetch('/api/admin/reports/' + id + '/review', { method: 'POST', credentials: 'same-origin' }); }",
                reportId);

            store.AddBotLog("Report #" + reportId + " marked as reviewed.");
        }
        finally
        {
            await page.CloseAsync();
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (context != null) await context.CloseAsync();
        if (browser != null) await browser.CloseAsync();
        playwright?.Dispose();
        await base.StopAsync(cancellationToken);
    }
}
