# The Verification Trap

White Box lab · Advanced · ID: `chained-email-verification-blind-xss-01`

- Path: `C:\Users\abdal\Documents\Qoder\2026-12-01\8721fa80\TheVerificationTrap`
- URL: http://localhost:5023

## Run

```
cd C:\Users\abdal\Documents\Qoder\2026-12-01\8721fa80\TheVerificationTrap
dotnet run --urls http://localhost:5023
```

## Credentials

| Account | Email | Password |
| --- | --- | --- |
| player | player@awarex.test | Player@1234 |
| omar | omar@awarex.test | Omar@1234 |

The admin bot logs in automatically; there is no manual admin login.

Progress and email changes are stored in memory. Restarting the app resets everything.

## Solve

### Stage 1 — Verify an email you don't own (race)

1. Open http://localhost:5023/login.html.
2. Sign in: `player@awarex.test` / `Player@1234`.
3. Sidebar → **Email Settings**.
4. In **Verify Email**, click **Resend Code**.
5. Open a new tab: http://localhost:5023/mail.html.
6. On the newest card (email `player@awarex.test`), click **Copy code**.
7. Back on Email Settings, paste the code into **Verification code**.
8. In **New email address**, type `player2@awarex.test`.
9. Click **Change Email**, then **immediately** click **Verify Email** (both clicks within ~2 seconds).
10. Wait ~3 seconds: "Your email address is verified."
11. Reload the page: Current Email is `player2@awarex.test`, Verified.
12. Sidebar → **Challenge Progress**: Stage 1 is Complete.

### Stage 2 — Self-XSS on your profile

13. On **Email Settings**, click **Resend Code**.
14. On the `mail.html` tab, copy the newest code (email `player2@awarex.test`).
15. Back on Email Settings, paste it into **Verification code**.
16. In **New email address**, paste exactly:
    ```
    <img src=x onerror=fetch('/api/lab/xss/trigger',{method:'POST'})>
    ```
17. Click **Change Email**, then **immediately** click **Verify Email**.
18. Reload: Current Email shows a broken-image icon (the stored payload).
19. Sidebar → **My Profile**. The payload runs in your own session.
20. Sidebar → **Challenge Progress**: Stage 2 is Complete (`student` execution event listed).

### Stage 3 — Blind XSS in the admin bot

21. Sidebar → **Community Forum** → **New Thread**.
22. Title `Lab check`, Content `test` → **Post Thread**.
23. On the thread page, click **Report Thread**.
24. Wait 15 seconds (the bot opens its reports and visits your profile).
25. Sidebar → **Challenge Progress**: all stages Complete, final flag unlocked.
26. Sidebar → **Lab Vault**: the flag is displayed.

## Flag

```
AWAREX{THE_VERIFICATION_TRAP_COMPLETE}
```

Optional: top-right **Submit Flag** → paste the flag → **Check** → "Flag accepted".

## Troubleshooting

- Verify says "invalid or expired": you clicked Verify after the 2-second change finished. Click **Resend Code**, copy the new code, repeat the two clicks faster.
- Login says "Invalid email or password": a previous run already changed `player`'s email. Restart the app to reset the data.
- Stage 2 does not fire: the profile email must be the `<img ...>` payload. Redo steps 13–19.
- Stage 3 does not unlock: wait a few more seconds, then reload progress; the bot needs its 7-second profile visit.
