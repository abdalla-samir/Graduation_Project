# 2FA OTP Brute Force (No Rate Limiting)

## Credentials

| Role              | Username | Password      | Notes                                                                                           |
| ----------------- | -------- | ------------- | ----------------------------------------------------------------------------------------------- |
| Victim (target)   | `omar`   | `Omar@1234`   | 2FA enabled. The real code is emailed to `omar@university.test` — you have **no** access to it. |
| Player (practice) | `player` | `Player@1234` | Normal path only. The code appears in the Demo Mailbox (`mail.html`).                           |

- OTP: **4 digits**, random, valid **5 minutes**.
- Flag: `LAB{OTP_BRUTE_FORCE_NO_RATE_LIMIT}`

## Run locally

From this lab folder, run:

```powershell
dotnet run --project './source/Awarex0tplab/Awarex0tplab.csproj' --launch-profile http
```

Open [localhost:5117](http://localhost:5117).
