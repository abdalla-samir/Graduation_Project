async function portalInit() {
  var r = await request("/api/auth/me");

  if (!r.ok) {
    location.replace("./login.html");
    return null;
  }

  var u = r.data;

  document.querySelectorAll("[data-fill]").forEach(function (el) {
    var value = u[el.getAttribute("data-fill")];
    if (value !== undefined && value !== null) el.textContent = value;
  });

  document.querySelectorAll("[data-admin]").forEach(function (el) {
    el.hidden = u.role !== "Admin";
  });

  await initApp(false);

  var name = u.username || "";
  document.querySelectorAll("[data-user-name]").forEach(function (el) {
    el.textContent = name;
  });
  document.querySelectorAll("[data-initial]").forEach(function (el) {
    el.textContent = name.charAt(0).toUpperCase();
  });

  var pending = document.querySelector("[data-pending-banner]");
  if (pending) pending.hidden = u.isEmailVerified;

  return u;
}
