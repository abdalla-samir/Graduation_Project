(function () {
  var toastEl = document.getElementById("toast");
  var toastTimer = null;

  function toast(text) {
    toastEl.textContent = text;
    toastEl.classList.remove("translate-x-full");
    clearTimeout(toastTimer);
    toastTimer = setTimeout(function () {
      toastEl.classList.add("translate-x-full");
    }, 2500);
  }

  document.addEventListener("click", async function (e) {
    var b = e.target.closest("[data-add]");
    if (!b) return;

    b.disabled = true;
    var r = await postJson("/api/cart/add", {
      productId: Number(b.dataset.add),
      quantity: 1
    });
    b.disabled = false;

    if (r.status === 401) {
      location.href = API.login;
      return;
    }

    if (!r.ok) {
      toast("Could not add this item.");
      return;
    }

    toast("Added to cart");
  });

  initApp(false);
})();
