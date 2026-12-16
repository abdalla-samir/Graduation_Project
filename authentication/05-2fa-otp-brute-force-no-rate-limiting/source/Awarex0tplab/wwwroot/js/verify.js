var form = document.getElementById("code-form");
var msg = document.getElementById("msg");
var box = document.getElementById("msg-box");
var expiryEl = document.getElementById("expiry");

(async function () {
  if (!sessionId()) {
    location.replace("./login.html");
    return;
  }

  var r = await request("/api/dashboard");
  if (r.ok) {
    location.replace("./dashboard.html");
  }
})();

function tickExpiry() {
  var loginAt = Number(sessionStorage.getItem("lab.loginAt") || 0);
  var expiresIn = Number(sessionStorage.getItem("lab.expiresIn") || 300);

  if (!loginAt) {
    expiryEl.textContent = "This code is valid for " + Math.floor(expiresIn / 60) + " minutes.";
    return;
  }

  var remaining = Math.max(0, Math.floor((loginAt + expiresIn * 1000 - Date.now()) / 1000));
  var m = Math.floor(remaining / 60);
  var s = remaining % 60;
  expiryEl.textContent = remaining > 0
    ? "This code expires in " + m + ":" + (s < 10 ? "0" : "") + s
    : "This code has expired.";
}

tickExpiry();
setInterval(tickExpiry, 1000);

form.addEventListener("submit", async function (e) {
  e.preventDefault();
  box.classList.add("hidden");

  var r = await request("/api/2fa/verify", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({
      sessionId: sessionId(),
      code: document.getElementById("code").value.trim()
    })
  });

  if (r.ok && r.data && r.data.verified) {
    location.href = "./dashboard.html";
    return;
  }

  showMsg(msg, errorText(r, "Incorrect verification code."), "error");
  box.classList.remove("hidden");
});
