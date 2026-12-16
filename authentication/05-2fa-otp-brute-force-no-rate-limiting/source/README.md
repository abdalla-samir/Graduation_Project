# 2FA OTP Brute Force (No Rate Limiting)

| | |
|---|---|
| **Lab name** | 2FA OTP Brute Force (No Rate Limiting) |
| **Project path** | `C:\Users\abdal\Documents\Qoder\2026-12-01\1983d28c\repo\2FA OTP Brute Force (No Rate Limiting)\lab\Awarex0tplab` |
| **Zip** | `C:\Users\abdal\Documents\Qoder\2026-12-01\1983d28c\repo\2FA OTP Brute Force (No Rate Limiting)\2FA OTP Brute Force (No Rate Limiting).zip` |
| **URL** | `http://localhost:5117` |
| **Weakness** | Improper Authentication — OTP verification with no attempt limit |
| **Reference** | HackerOne #1664974 · Cloudflare Public Bug Bounty (Low) |

## Credentials

| Role | Username | Password | Notes |
|---|---|---|---|
| Victim (target) | `omar` | `Omar@1234` | 2FA enabled. The real code is emailed to `omar@university.test` — you have **no** access to it. |
| Player (practice) | `player` | `Player@1234` | Normal path only. The code appears in the Demo Mailbox (`mail.html`). |

- OTP: **4 digits**, random, valid **5 minutes**.
- Flag: `LAB{OTP_BRUTE_FORCE_NO_RATE_LIMIT}`

## The vulnerability

`POST /api/2fa/verify` compares the submitted code directly. There is no per-session attempt counter, no lockout, and no backoff, so all 10,000 possible 4-digit codes can be tried before the code expires.

White-box locations:

- `Controllers/twofactorcontroller.cs:38` — code compared, no attempt check
- `services/otpservices.cs:9` — code space 0000–9999
- `services/otpservices.cs:14` — 5-minute expiry
- `models/otprecord.cs` — no attempts/lockout fields
- `Controllers/dashbordcontroller.cs:54` — flag is returned only for `omar`

## Setup

1. Open a terminal in the project path and run `dotnet run`.
2. Open `http://localhost:5117` in a browser proxied through Burp (`127.0.0.1:8080`).

## Solve steps (Burp Suite)

1. On the homepage click **Sign In**.
2. Sign in with **`omar` / `Omar@1234`**.
3. You land on **Enter Code**: a 4-digit field and a 5:00 countdown. The real code was sent to Omar's email, which you cannot read.
4. In Burp, go to **Proxy → Intercept** and turn **Intercept is on**.
5. In the browser, type any code (e.g. `0000`) and click **Verify**.
6. Burp catches `POST /api/2fa/verify` with a body like `{"sessionId":"…","code":"0000"}`.
7. Right-click the request → **Send to Intruder** → open the **Intruder** tab.
8. **Positions** tab: click **Clear §**, then select only the code value `0000` and click **Add §**. The body must read `"code":"§0000§"` with **one** payload position. Leave `sessionId` untouched.
9. **Payloads** tab: Payload type **Numbers** → From `0`, To `9999`, Step `1`, Min integer digits `4`, Max integer digits `4`.
10. Click **Start attack**. Burp sends all 10,000 codes back to back.
11. Sort the results by **Status** (or **Length**):
    - wrong code → `401` and body `Incorrect OTP`
    - correct code → `200` and body `{"verified":true,…}`
    - any attempt after the hit → `400` and body `OTP already used`
12. Open the `200` request and confirm `"message":"Verification successful"`. Do **not** log out — the browser tab holds the same `sessionId`, now verified.
13. In that same browser tab, open `http://localhost:5117/dashboard.html`. The dashboard loads as **Omar** and shows the **Flag** card.
14. Copy the flag `LAB{OTP_BRUTE_FORCE_NO_RATE_LIMIT}`. Optionally click **Submit Flag** in the header, paste it, and press **Check** — the banner "Correct! Challenge solved." appears.

> The 5-minute countdown starts at login. If the attack outlives it (Burp Community throttles Intruder), sign in again, capture the new request, and update the `sessionId` value in Intruder before restarting.

## Fix

Add a per-session failed-attempt counter and lock verification after ~5 failures (temporary lockout/backoff or forced re-login). Prefer 6-digit codes and basic rate limiting so the full space is impractical even without a lockout.
