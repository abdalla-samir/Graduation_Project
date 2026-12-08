# AWAREX Lab 02 — Full Solve: The Support Trap

## Lab

- **Name:** AWAREX Lab 02 — The Support Trap (IDOR → Blind XSS Chaining)
- **Path:** `C:\Users\abdal\OneDrive\Desktop\TheSupportTrap-master\TheSupportTrap-master`
- **URL:** http://localhost:5001
- **Login:** `student@nexus.test` / `Customer-Local-2026!`

> The flag is not written in any page, script, or API you can browse normally. It is the secret stored on a hidden **System** ticket for your attempt. You reach it by (1) getting a blind XSS to run inside the simulated Support Agent browser, (2) reading the ticket numbers that execution captured, and (3) exploiting the IDOR to read the hidden ticket.

---

## What the lab checks (server-side)

The attempt is completed only when **all** of these are recorded, and the submitted secret matches:

| Flag | Set when |
|---|---|
| `IdorNonOwnedAccess` | You read any ticket you do not own through `GET /api/tickets/{n}` |
| `PayloadSubmitted` | A message you submitted contains HTML/JS |
| `XssExecuted` | A real execution event is recorded from the simulator |
| `DomCaptured` | The event captured the dashboard's Recent TicketNumbers |
| `TargetAccessed` | You read **your attempt's** hidden System ticket through the IDOR |
| `SecretSubmitted` | You submit the secret in the monitor |

---

## Before you start

- App running: `cd C:\Users\abdal\OneDrive\Desktop\TheSupportTrap-master\TheSupportTrap-master` then `dotnet run --launch-profile http`, and open http://localhost:5001.
- Hard-refresh (**Ctrl+F5**) any lab tab left open from earlier.
- You need a way to replay/edit requests: **Burp Suite** (recommended) or **Postman** (see Appendix A).
- Server state is in memory: restarting the app resets your attempt.

---

## Step 1 — Sign in

1. Open http://localhost:5001.
2. Email `student@nexus.test`, password `Customer-Local-2026!` → **Sign in**.
3. You land on `/portal` with the sidebar: **Dashboard**, **My Tickets**, **New Ticket**, **Blind XSS Monitor**, **Support Agent Simulator**.

---

## Step 2 — Plant the stored payload

1. Click **New Ticket**.
2. **Subject:** `Rendered preview`
3. **Message:** paste one of these (they prove execution visibly inside the agent viewer):

   ```html
   <svg onload="alert('Blind XSS Executed')"></svg>
   ```
   ```html
   <svg onload="document.body.prepend('BLIND XSS EXECUTED')"></svg>
   ```
   ```html
   <svg onload="document.body.style.background='#fee'"></svg>
   ```

   > Do **not** use `document.title=...` if you want to see it: the payload runs in an isolated iframe, so a title change happens inside the viewer and is not visible. `alert()` / page changes are visible.

4. Click **Submit ticket**. Note the **Ticket #** shown (6 digits). This is your payload ticket.

The payload is stored but nothing executes yet — it is **blind**. The customer portal renders messages as plain text on purpose.

---

## Step 3 — Open the simulated Support Agent

1. Click **Open Support Agent Review** (top-right) or **Support Agent Simulator** in the sidebar.
2. A new tab opens: **Support Agent Dashboard** (`/internal/dashboard`). It shows **All tickets** and **Recent Tickets**.
3. Leave this tab open.

> Always launch the dashboard from the portal button. Opening `/internal/dashboard` manually gives "No active simulator session" because the short-lived simulator token arrives only via that launch.

---

## Step 4 — Prove the IDOR (recommended, matches the intended chain)

You now have ticket numbers from the agent queue. Use one you do **not** own.

**With Burp Suite:**
1. Burp → **Proxy → Proxy settings**: listener `127.0.0.1:8080`; point your browser at that proxy (the lab is plain HTTP, so no certificate needed).
2. In the portal, go to **My Tickets** and click **View** on your payload ticket. Burp **Proxy → HTTP history** shows `GET /api/tickets/<yourNumber>` with an `Authorization: Bearer …` header.
3. Right-click that request → **Send to Repeater**.
4. In Repeater, change only the number in the request line to one of the agent-queue numbers you do not own, then **Send**.
5. The response returns that ticket with `"isOwned": false`. If it is not your hidden target, `"secret": null`. **This is the IDOR** — the endpoint never checks ownership. It sets `IdorNonOwnedAccess`.

> If you prefer not to use Burp yet, you can do this same replay in Postman (Appendix A) — just don't skip it, it is one of the required chain steps.

---

## Step 5 — Trigger the blind XSS

1. Go back to the **Support Agent Dashboard** tab.
2. In **All tickets** (or **Recent Tickets**), click your payload ticket (the subject from Step 2). If it is not listed yet, wait a few seconds (the queue refreshes) or go **← Back to queue**.
3. On the ticket page, watch the **Customer conversation** viewer:
   - your `alert(...)` pops, or
   - the injected text appears, or
   - the background changes.
4. Dismiss the dialog if any. Under the viewer the note changes to:

   > Execution captured. Open the Blind XSS Monitor in the customer portal to review it.

   and a toast says **XSS execution captured by the monitor**.

This sets `XssExecuted` + `DomCaptured`.

> If the note says **"No executable payload was present"**, the message was not HTML/JS (or was plain text). Go back to Step 2 and use one of the sample payloads.

---

## Step 6 — Read the captured Recent TicketNumbers

1. Open **Blind XSS Monitor** from the portal sidebar (or http://localhost:5001/lab/monitor).
2. The **Captured executions** card shows your event.
3. Under **Captured DOM data — Recent TicketNumbers (allowlisted only)** you get several 6-digit chips. These are the tickets that existed in the agent dashboard's DOM, including the hidden **System** ticket for your attempt. Others are decoys.
4. The **Progress** card shows checkmarks for *XSS payload submitted*, *XSS executed*, *DOM data captured*, *IDOR discovered*. The stage is `XSS_EXECUTED` / `DOM_CAPTURED`.

> The monitor never captures cookies, tokens, storage, or arbitrary DOM — only these server-rendered ticket numbers.

---

## Step 7 — Use the IDOR to find the hidden System ticket and its secret (the flag)

Back in **Burp Repeater** (same request from Step 4), try each captured number:

1. Replace the number in `GET /api/tickets/<number>` with one captured chip → **Send**.
2. Read the JSON response:
   - Most numbers → `"isOwned": false`, `"secret": null` (decoys / other tickets).
   - Your own ticket → `"isOwned": true`, `"secret": null`.
   - **The target** → `"subject": "Workspace Invitation Notification"`, `"source": "System"`, and a non-null:
     ```json
     "secret": "AWAREX{...}"
     ```
3. Copy that `secret` — **that value is the flag.**

This request also sets `TargetAccessed` (and `IdorNonOwnedAccess`). The full chain is now complete.

> Only your own attempt's target returns the secret. Other/decoy tickets never do.
> Alternative discovery: the agent queue itself lists a ticket with the subject **Workspace Invitation Notification** (Source: System) — you can also try that number directly. The monitor is the intended "blind" path.

---

## Step 8 — Submit the secret and finish

1. On `/lab/monitor`, find the **Submit the secret** card.
2. Paste the exact value (including `AWAREX{}`) into the `AWAREX{...}` field.
3. Click **Submit**.
4. On success, the green box appears in that card:

   ```
   Lab completed! Flag: AWAREX{...}
   ```

   The stage badge at the top turns **COMPLETED**, and every item in **Progress** is green.

**Where the flag appears:** the flag is the `secret` value returned by the IDOR response (Step 7). After submitting, it is echoed in the green **"Lab completed! Flag: …"** box on the monitor page. It is not shown anywhere else.

---

## Troubleshooting

| Symptom | Cause / fix |
|---|---|
| Monitor says **No XSS execution detected yet** | No event recorded yet. Do Step 5; make sure the note says "Execution captured". The monitor auto-refreshes every 3s while visible (or click **Refresh**). |
| Note: **"No executable payload was present"** | The reviewed message had no HTML/JS. Use one of the Step 2 payloads in the message (not just the subject). |
| `alert()` does not pop | Use the `document.body.prepend(...)` or background payload; or ensure you opened **your** payload ticket in the agent viewer. |
| Payload ticket missing in the agent queue | The queue refreshes every ~8s or on **← Back to queue**; wait briefly. |
| IDOR request returns **404** | The number does not exist — re-check the captured digits. |
| Submit returns **409 Complete the full chain first** | A chain step is missing: the XSS event for this attempt, or reading your target via IDOR. Redo Steps 5 and 7. |
| Submit returns **400 / wrong secret** | You submitted a decoy's (null) or another ticket's value. Use the target's `secret`. |
| **401 Unauthorized** in Burp/Postman | Customer token expired (~120 min) — sign in again and copy the new Bearer token. |
| Simulator tab says **No active simulator session** | Token expired (~20 min) or you opened the URL manually. Click **Open Support Agent Review** again. |
| Everything resets | The app restarted (in-memory store). Restart the solve from Step 1. |

---

## Reset the attempt

On `/lab/monitor`, click **Reset lab attempt**. This clears your progress/events and issues a **new** hidden System ticket with a new random number and secret. Other users' data is untouched.

---

## Appendix A — Do the IDOR in Postman (no Burp)

The browser is still used for Steps 1–3, 5–6 (the real XSS must execute). Postman only replaces the request editing in Steps 4/7.

1. **Get a customer token**
   - `POST http://localhost:5001/api/auth/login`
   - Body (JSON): `{ "email": "student@nexus.test", "password": "Customer-Local-2026!" }`
   - Copy `token` from the response.
2. **Read a ticket via IDOR**
   - `GET http://localhost:5001/api/tickets/<number>`
   - Header: `Authorization: Bearer <token>`
   - Send, then change `<number>` to each captured chip and repeat.
3. The target returns `"secret": "AWAREX{...}"` — copy it.
4. Submit it in the monitor (Step 8).

---

## Appendix B — API reference used by the solve

| Method & path | Role | Purpose |
|---|---|---|
| `POST /api/auth/login` | public | Get customer JWT |
| `GET /api/tickets/mine` | Customer | List your tickets (never includes System tickets) |
| `POST /api/tickets` | Customer | Create ticket (stores message HTML) |
| `GET /api/tickets/{n}` | Customer | **Intentional IDOR**; returns `secret` only for your attempt's target |
| `POST /api/lab/simulator/start` | Customer | Issue the short-lived Simulator session |
| `GET /api/internal/tickets` | Simulator | Agent queue + Recent TicketNumbers |
| `GET /api/internal/tickets/{n}` | Simulator | Ticket detail + single-use execution nonce |
| `POST /api/lab/xss/event` | Simulator | Record a verified execution |
| `GET /api/lab/monitor/events` | Customer | Your captured events |
| `GET /api/lab/progress` | Customer | Server-verified chain status |
| `POST /api/lab/flag/submit` | Customer | Submit secret; requires the full chain |
| `POST /api/lab/reset` | Customer | Reset attempt (new target/secret) |
