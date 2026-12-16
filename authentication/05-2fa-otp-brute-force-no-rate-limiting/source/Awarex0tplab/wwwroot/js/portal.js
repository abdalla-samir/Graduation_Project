async function portalInit() {
  var r = await request("/api/dashboard");

  if (r.status === 403) {
    location.replace("./verify.html");
    return null;
  }

  if (!r.ok) {
    setSessionId(null);
    location.replace("./login.html");
    return null;
  }

  var u = r.data;

  document.querySelectorAll("[data-fill]").forEach(function (el) {
    var value = u[el.getAttribute("data-fill")];
    if (value !== undefined && value !== null) el.textContent = value;
  });

  var name = u.fullName || "";
  document.querySelectorAll("[data-user-name]").forEach(function (el) {
    el.textContent = name;
  });
  document.querySelectorAll("[data-initial]").forEach(function (el) {
    el.textContent = name.charAt(0).toUpperCase();
  });
  document.querySelectorAll("[data-in]").forEach(function (el) {
    el.hidden = false;
  });
  document.querySelectorAll("[data-out]").forEach(function (el) {
    el.hidden = true;
  });

  return u;
}
