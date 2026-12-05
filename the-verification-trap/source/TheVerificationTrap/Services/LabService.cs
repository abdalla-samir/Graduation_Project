using TheVerificationTrap.Data;
using TheVerificationTrap.Models;

namespace TheVerificationTrap.Services;

public class LabService
{
    private readonly LabDataStore store;

    public LabService(LabDataStore store) => this.store = store;

    public LabProgress Progress(int userId) => store.GetProgress(userId);

    public void CompleteStage1(int userId)
    {
        var p = store.GetProgress(userId);
        p.Stage1Completed = true;
        Recompute(p);
    }

    public void CompleteStage2(int userId)
    {
        var p = store.GetProgress(userId);
        if (!p.Stage1Completed) return;
        p.Stage2Completed = true;
        if (HasAdminTrigger(userId)) p.Stage3Completed = true;
        Recompute(p);
        store.AddBotLog("Student JavaScript execution recorded in the student context.");
    }

    public bool CompleteStage3(int userId)
    {
        var p = store.GetProgress(userId);
        if (!p.Stage1Completed || !p.Stage2Completed) return false;
        p.Stage3Completed = true;
        Recompute(p);
        store.AddBotLog("Admin browser confirmed JavaScript execution on a user profile.");
        return true;
    }

    private bool HasAdminTrigger(int userId)
    {
        lock (store.Gate)
            return store.XssEvents.Any(e => e.StudentId == userId && e.ExecutionContext == "admin" && e.Status == "triggered");
    }

    private static void Recompute(LabProgress p)
    {
        p.FinalFlagUnlocked = p.Stage1Completed && p.Stage2Completed && p.Stage3Completed;
        p.UpdatedAt = DateTime.UtcNow;
    }
}
