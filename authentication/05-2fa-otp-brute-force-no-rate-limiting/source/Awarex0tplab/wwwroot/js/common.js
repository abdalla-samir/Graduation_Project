function $(sel, root) {
  return (root || document).querySelector(sel);
}

function $$(sel, root) {
  return Array.prototype.slice.call((root || document).querySelectorAll(sel));
}

function sessionId() {
  try {
    return sessionStorage.getItem("lab.sessionId") || "";
  } catch (e) {
    return "";
  }
}

function setSessionId(id) {
  try {
    if (id) sessionStorage.setItem("lab.sessionId", id);
    else sessionStorage.removeItem("lab.sessionId");
  } catch (e) {}
}

async function request(path, opts) {
  opts = opts || {};
  var headers = Object.assign({}, opts.headers || {});
  var sid = sessionId();
  if (sid) headers["X-Session-Id"] = sid;

  var res;
  try {
    res = await fetch(path, Object.assign({}, opts, { headers: headers }));
  } catch (e) {
    return { ok: false, status: 0, data: null };
  }

  var data = null;
  var text = await res.text();
  try {
    data = text ? JSON.parse(text) : null;
  } catch (e) {
    data = text;
  }

  return { ok: res.ok, status: res.status, data: data };
}

function errorText(r, fallback) {
  if (r.data && typeof r.data === "object" && r.data.message) return r.data.message;
  if (typeof r.data === "string" && r.data) return r.data;
  return fallback;
}

function showMsg(el, text, kind) {
  var colors = { error: "text-danger", ok: "text-green-700", warn: "text-cta" };
  el.className = "text-sm " + (colors[kind] || "text-text-secondary");
  el.textContent = text;
}

function setPanel(el, open) {
  var closed = (el.dataset.closed || "").split(" ").filter(Boolean);
  var opened = (el.dataset.opened || "").split(" ").filter(Boolean);
  closed.forEach(function (c) {
    el.classList.toggle(c, !open);
  });
  opened.forEach(function (c) {
    el.classList.toggle(c, open);
  });
}

function closeMenus() {
  $$("[data-panel]").forEach(function (p) {
    setPanel(p, false);
  });
  var overlay = $("#overlay");
  if (overlay) overlay.classList.add("hidden");
}

function openMenu(id) {
  closeMenus();
  var panel = $("#" + id);
  if (!panel) return;
  setPanel(panel, true);
  var overlay = $("#overlay");
  if (overlay) overlay.classList.remove("hidden");
}

function showModal(id) {
  var el = $("#" + id);
  if (!el) return;
  el.classList.remove("hidden");
  el.classList.add("flex");
}

function hideModals() {
  $$(".fixed.z-70").forEach(function (el) {
    el.classList.add("hidden");
    el.classList.remove("flex");
  });
}

document.addEventListener("click", function (e) {
  var open = e.target.closest("[data-menu-open]");
  if (open) {
    openMenu(open.getAttribute("data-menu-open"));
    return;
  }
  if (e.target.closest("[data-menu-close]") || e.target.id === "overlay") closeMenus();

  if (e.target.closest("[data-logout]")) {
    request("/api/auth/logout", { method: "POST" }).finally(function () {
      setSessionId(null);
      location.href = "./index.html";
    });
    return;
  }

  if (e.target.closest("[data-flag-open]")) {
    closeMenus();
    showModal("flag-modal");
    return;
  }

  if (e.target.closest("[data-modal-close]")) {
    hideModals();
    return;
  }

  if (e.target.closest("[data-top]")) {
    window.scrollTo({ top: 0, behavior: "smooth" });
  }
});

document.addEventListener("submit", async function (e) {
  if (e.target && e.target.id === "flag-form") {
    e.preventDefault();
    var flag = $("#flag-input").value.trim();
    var r = await request("/api/lab/check-flag", {
      method: "POST",
      headers: { "Content-Type": "application/x-www-form-urlencoded" },
      body: "flag=" + encodeURIComponent(flag)
    });

    hideModals();
    var title = $("#result-title");
    var text = $("#result-text");
    var flagEl = $("#result-flag");

    if (r.ok && r.data && r.data.solved) {
      title.textContent = "Flag accepted";
      text.textContent = "Challenge solved.";
      flagEl.classList.add("hidden");
      try {
        localStorage.setItem("lab.solved", "true");
      } catch (err) {}
      var banner = $("#banner");
      if (banner) banner.classList.remove("hidden");
    } else {
      title.textContent = "Not solved yet";
      text.textContent = "That is not the flag.";
      flagEl.classList.add("hidden");
    }

    showModal("result-modal");
  }
});

(function () {
  try {
    if (localStorage.getItem("lab.solved") === "true") {
      document.addEventListener("DOMContentLoaded", function () {
        var banner = $("#banner");
        if (banner) banner.classList.remove("hidden");
      });
    }
  } catch (e) {}
})();

(function () {
  document.addEventListener("DOMContentLoaded", function () {
    var loggedIn = !!sessionId();
    $$("[data-in]").forEach(function (el) {
      el.hidden = !loggedIn;
    });
    $$("[data-out]").forEach(function (el) {
      el.hidden = loggedIn;
    });
  });
})();
