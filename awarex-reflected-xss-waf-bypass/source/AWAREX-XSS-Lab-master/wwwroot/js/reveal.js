(function () {
  var body = document.body;
  var panel = document.getElementById("exploit-flag");
  var value = document.getElementById("exploit-flag-value");
  if (!body || !panel || !value) return;

  var injected = false;
  for (var i = 0; i < body.attributes.length; i++) {
    if (body.attributes[i].name !== "class") {
      injected = true;
      break;
    }
  }
  if (!injected) return;

  fetch("/lab/reveal", { method: "POST", credentials: "same-origin" })
    .then(function (r) { return r.ok ? r.json() : null; })
    .then(function (data) {
      if (!data || !data.flag) return;
      value.textContent = data.flag;
      panel.classList.remove("hidden");
    })
    .catch(function () {});
})();
