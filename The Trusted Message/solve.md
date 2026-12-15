# The Trusted Message — DOM-Based XSS

## Lab Overview

**Lab:** The Trusted Message  
**Platform:** SECAWARE  
**Category:** Web Security  
**Vulnerability:** DOM-Based Cross-Site Scripting (DOM XSS)  
**Focus:** Web Messages (`postMessage`) and URL Handling  
**Difficulty:** Black Box

This lab demonstrates how insecure message handling and weak URL validation can lead to DOM-Based Cross-Site Scripting (XSS).

The objective is to analyze how an external message reaches the Announcement Preview page, identify the vulnerable URL handling logic, and demonstrate JavaScript execution within the preview page's origin.

---

## 1. Lab Environment

The lab uses two separate local origins:

| Component | URL |
|---|---|
| Announcement Preview | `http://localhost:5001` |
| External Message Sender | `http://localhost:5002` |

The External Message Sender communicates with the Announcement Preview using the browser's `window.postMessage()` API.

---

## 2. Vulnerability Analysis

### Step 1: Locate the Message Handler

The first step was to inspect the Announcement Preview JavaScript code and identify where incoming messages are handled.

The following code was identified:

```javascript
window.addEventListener("message", function (event) {
    var received = event.data;

    if (typeof received !== "string" || !received.trim()) return;

    var senderOrigin = event.origin || "unknown";
});
```

**Analysis:**

- `window.addEventListener("message", ...)` listens for incoming messages.
- `event.data` contains the received message.
- `event.origin` identifies the sender's origin.

This handler is responsible for processing messages sent to the Announcement Preview window.

### Step 2: Identify the Message Source

Next, the External Message Sender JavaScript was inspected.

The following code was identified:

```javascript
targetFrame.contentWindow.postMessage(value, "*");
```

**Analysis:**

- `targetFrame.contentWindow` references the target iframe's window.
- `postMessage()` sends the message to the target window.
- `value` contains the message being sent.
- `"*"` allows the message to be sent without restricting the target origin.

This identifies how the external sender delivers data to the Announcement Preview.

### Step 3: Identify the URL Sink

The next step was to trace how the received message is validated and used.

The following validation function was identified:

```javascript
function isValidUrl(value) {
    return value.includes("http:");
}
```

The received value is then passed to:

```javascript
window.location.href = received;
```

**Analysis:**

The validation only checks whether the received string contains `http:` anywhere.

It does not properly validate the URL scheme or ensure that the received value is a trusted announcement URL.

The value is subsequently assigned to `window.location.href`, creating an unsafe URL-handling flow.

---

## 3. Exploitation

### Step 4: Prepare the Payload

The following payload was entered into the External Message Sender:

```javascript
javascript:print()//http:
```

**Payload breakdown:**

- `javascript:` specifies a JavaScript URL.
- `print()` invokes the browser's print function.
- `//http:` comments out the remaining text.
- The `http:` substring satisfies the weak validation function.

The payload demonstrates how the validation can be bypassed.

### Step 5: Deliver the Message

After preparing the payload:

1. Return to the Security Audit page.
2. Open the External Message Sender if necessary.
3. Ensure the payload is saved.
4. Click **Deliver Exploit** in the Victim Browser Simulation.
5. Observe the Announcement Preview receiving and processing the message.

The message passes the weak URL validation and is assigned to `window.location.href`.

### Step 6: Verify JavaScript Execution

The lab reports the following execution status:

**DOM XSS Successfully Executed**

The execution proof confirms that JavaScript execution was verified within the Announcement Preview origin.

The lab also records the message origin:

```text
http://localhost:5002
```

This completes the exploitation workflow.

---

## 4. Root Cause

The vulnerability results from a combination of insecure design decisions:

1. **Weak URL validation:** Checking for a substring such as `http:` does not establish that a URL is safe.
2. **Unsafe URL assignment:** Untrusted message data is assigned directly to `window.location.href`.
3. **Unrestricted target origin:** The sender uses `"*"` as the target origin in `postMessage()`.

The main issue is trusting externally supplied data without proper validation before using it in a sensitive browser operation.

---

## 5. Security Recommendations

To prevent this type of vulnerability:

- Validate incoming message origins using an explicit allowlist.
- Restrict `postMessage()` to the expected target origin instead of using `"*"`.
- Validate URLs using the browser's `URL` API.
- Allow only explicitly approved URL schemes, such as `https:`.
- Validate the expected hostname and destination path.
- Never use untrusted input in sensitive browser operations without appropriate validation.

Example of a stricter URL validation approach:

```javascript
function isValidUrl(value) {
    try {
        const url = new URL(value);

        return (
            url.protocol === "https:" &&
            url.hostname === "trusted.example.com"
        );
    } catch {
        return false;
    }
}
```

The hostname above is an example and should be replaced with the actual trusted destination.

---

## 6. Key Takeaways

This lab demonstrates several important web security concepts:

- How `window.postMessage()` enables communication between browser windows.
- How to identify message sources and message handlers.
- How to trace untrusted data from its source to a URL sink.
- Why substring-based URL validation is insufficient.
- How unsafe URL handling can lead to DOM-Based XSS.
- Why origin validation and strict URL validation are important.

**Investigation flow:**

```text
External Message Sender
        |
        | window.postMessage()
        v
Announcement Preview
        |
        | Message Handler
        v
Incoming Message (event.data)
        |
        | Weak URL Validation
        v
window.location.href
        |
        v
JavaScript Execution
```

---

## 7. Lab Result

**Status:** Successfully Completed

**Vulnerability:** DOM-Based Cross-Site Scripting (DOM XSS)

**Execution:** Verified in the Announcement Preview origin.

This lab provided practical experience in analyzing browser message communication, tracing untrusted input, identifying an unsafe URL sink, and understanding the security implications of weak validation.

---

*Disclaimer: This write-up documents an intentionally vulnerable educational lab. Perform security testing only in environments you own or are explicitly authorized to assess.*
