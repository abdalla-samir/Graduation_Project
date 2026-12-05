# AWAREX -- Backend API Documentation

**Project:** AWAREX University Course Search -- Reflected XSS CTF Lab\
**Backend Framework:** ASP.NET Core Web API (.NET 10)\
**API Type:** REST API\
**Data Storage:** In-memory

> **Playing the lab?** Credentials and the full solve steps are in
> [Section 9](#9-challenge-walkthrough).

## 1. Server Information

**Base URLs (local development):** - HTTPS: `https://localhost:7159` -
HTTP: `http://localhost:5213`

> These URLs work on the development machine. A frontend running on
> another device cannot use `localhost` to reach this backend.

## 2. Available Endpoints

### 2.1 Course Search

-   **Endpoint:** `/courses/search`
-   **Method:** `GET`
-   **Query parameter:** `q` (string, optional)
-   **Response content type:** `text/html`

Example:

``` http
GET /courses/search?q=CS201
```

A successful response (`200 OK`) is an HTML page containing the AWAREX
heading and matching course rows (ID, code, name, and credit hours).

If the WAF detects a blocked pattern, the endpoint returns
`400 Bad Request` with:

``` text
Request blocked by WAF
```

### 2.2 Flag Submission

-   **Endpoint:** `/api/flag/submit`
-   **Method:** `POST`
-   **Request content type:** `application/json`

Request body:

``` json
{
  "flag": "AWAREX{REFLECTED_XSS_WAF_BYPASS}"
}
```

Correct flag response (`200 OK`):

``` json
{
  "success": true,
  "message": "Congratulations! You completed the challenge."
}
```

Incorrect flag response (`400 Bad Request`):

``` json
{
  "success": false,
  "message": "Incorrect flag. Try again."
}
```

Empty flag response (`400 Bad Request`):

``` json
{
  "success": false,
  "message": "Flag cannot be empty."
}
```

### 2.3 Student Accounts and Session

Demo accounts (seeded in memory):

| Username | Password | Role |
| --- | --- | --- |
| `player` | `Player@1234` | Student (attacker) |
| `omar` | `Omar@1234` | Student (victim) |

- `POST /auth/login` — `application/x-www-form-urlencoded` body
  `username`, `password`. On success sets an `HttpOnly` `lab_session`
  cookie and returns `{ "message": "Signed in." }`. On failure returns
  `401` with `{ "message": "Invalid credentials" }`.
- `GET /auth/me` — returns `{ name, username, role }`, or `401` when
  not signed in.
- `POST /auth/logout` — removes the session and clears the cookie.

### 2.4 Lab Flag Check (front-end shell)

- `POST /lab/check-flag` — form field `flag`; returns
  `{ "solved": true|false, "message": "..." }`. This is the endpoint the
  portal's **Submit Flag** modal uses. The older `/api/flag/submit`
  JSON endpoint above is kept as well.

### 2.5 Flag Reveal on Exploit

- `POST /lab/reveal` — no body. Returns
  `{ "flag": "AWAREX{...}", "message": "Exploit confirmed." }` when the
  request carries the `lab_bypass` cookie; otherwise `403`.

The results page includes a hidden **Exploit confirmed** panel and
`js/reveal.js`. If the reflected markup attached an event handler to the
document body (proof that the WAF was bypassed and the markup executed),
the page calls `/lab/reveal` and displays the flag in that panel. The
`lab_bypass` cookie is set by `/courses/search` only when `q` passes the
WAF **and** contains a non-blocked event attribute such as `onresize`, so
the flag cannot be retrieved without first sending a bypassing payload.

## 3. WAF Configuration

The current `SimpleWaf` blocks these tag names: - `script`, `img`,
`svg`, `iframe`, `a`, `input`, `video`, `object`

It blocks these event names: - `onerror`, `onload`, `onclick`,
`onmouseover`, `onfocus`

The following names are not in the blacklist: - `body` - `onresize`

Matching is case-insensitive. The current implementation uses regular
expressions and checks blocked event names anywhere in the supplied
input, not only within HTML attributes.

## 4. CORS Configuration

The current `FrontendPolicy` allows any origin, header, and method. This
is a permissive development setting. Before deployment, replace it with
the actual frontend origin.

## 5. Frontend Integration Notes

The static portal lives in `wwwroot` and is served from the same origin
as the API (`UseDefaultFiles` + `UseStaticFiles`), so session cookies
work without CORS.

1.  `index.html` — university landing page.
2.  `courses.html` — course directory search form. It submits a normal
    `GET` to `/courses/search?q=...`, so the browser lands on the
    server-rendered results page.
3.  `login.html` — student sign-in (demo accounts shown on the page).
4.  `account.html` — signed-in student profile (calls `/auth/me`).
5.  `js/common.js` — shell helper: `/auth/me`, `/auth/logout`,
    `/lab/check-flag`, flag modal, menu/drawer wiring.
6.  `js/reveal.js` — loaded by the server-rendered search results page.
    Detects an injected event handler on the body and calls
    `/lab/reveal` to display the flag in the **Exploit confirmed**
    panel.
7.  The course-search endpoint returns **HTML**, not JSON. Handle
    `400 Bad Request` as a WAF-block response when the body contains
    `Request blocked by WAF`.

## 6. Running the Lab

Requirements: .NET 10 SDK and Node.js 20+.

1.  Build the stylesheet once (or after changing classes):

    ``` bash
    npm install
    npm run css
    ```

2.  Build and run the web app from the project folder:

    ``` bash
    dotnet restore
    dotnet run --launch-profile http
    ```

3.  Open the URL printed by `dotnet run` (the http profile uses
    `http://localhost:5213`).

**Important:** `localhost` refers to the current computer. If the
frontend runs on a different device, configure a network-accessible
backend address and ensure the relevant firewall/network settings permit
access.

## 7. Backend Components

  Component                 Responsibility
  ------------------------- ----------------------------------------------------
  `CoursesController`       Course search endpoint (reflected HTML)
  `FlagController`          JSON flag validation (`/api/flag/submit`)
  `AuthController`          `/auth/login`, `/auth/me`, `/auth/logout`
  `LabShellController`      `/lab/check-flag` (Submit Flag modal) and
                            `/lab/reveal` (flag shown when the exploit fires)
  `SimpleWaf`               Blacklist input filtering
  `LabData` / `SessionData` In-memory demo users and sessions
  `Course.cs`               Course data model
  `FlagRequest.cs`          Flag request model
  `Program.cs`              Configuration, static files, services
  `wwwroot/`                Portal front-end (plain HTML/JS + Tailwind)

## 8. Implementation Status and Scope

The current backend includes course search, HTML reflection, the simple
blacklist WAF, and flag validation. This documentation describes the
implemented API behavior; it does **not** claim that the full
exploit-chain scenario described in the original challenge specification
has been implemented or end-to-end tested.

**Deployment warning:** The search endpoint intentionally reflects the
query into HTML without encoding. Keep this training application
isolated and do not expose it publicly.

## 9. Challenge Walkthrough

### Credentials

| Username | Password | Role |
| --- | --- | --- |
| `player` | `Player@1234` | Student (attacker) |
| `omar` | `Omar@1234` | Student (victim) |

### Objective

`/courses/search` reflects `q` into the HTML page without encoding. A
blacklist WAF blocks some tags and events. Bypass the WAF, make injected
markup execute, and recover the flag.

### Solve Steps

1. Open the lab at `http://localhost:5213`, sign in as `player` (guest
   access also works), and go to **Course Search**.
2. Search for `CS201`. The results page shows `Search results for: CS201`
   — the value is inserted into the HTML unencoded.
3. Confirm the WAF: `q=<script>alert(1)</script>` →
   `400 Request blocked by WAF`.
4. Fuzz the blacklist. Blocked tags: `script`, `img`, `svg`, `iframe`,
   `a`, `input`, `video`, `object`. Blocked events: `onerror`, `onload`,
   `onclick`, `onmouseover`, `onfocus`. Not blocked: `body`, `onresize`.
5. Break out of the `<p>` wrapper with `">` and inject a second `<body>`
   tag carrying the unblocked event:

   ```text
   "><body onresize=print()>
   ```

   Open it directly:

   ```text
   http://localhost:5213/courses/search?q=%22%3E%3Cbody%20onresize%3Dprint()%3E
   ```

   The parser merges the second body tag's attributes onto the real
   `<body>`, so the page now carries `onresize="print()"`.
6. Resize the browser window. The print dialog opens — proof that the
   injected handler executed.
7. The results page shows the **Exploit confirmed** panel with the flag:

   ```text
   AWAREX{REFLECTED_XSS_WAF_BYPASS}
   ```

8. Click **Submit Flag** in the header, paste the flag, and confirm.
   It is validated by `POST /lab/check-flag` (also `POST
   /api/flag/submit` for JSON).
