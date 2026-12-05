(async function () {
  var rows = document.getElementById("cart-rows");
  var rowTpl = document.getElementById("cart-row");
  var empty = document.getElementById("empty");
  var content = document.getElementById("cart-content");

  function money(v) {
    return "$" + Number(v).toLocaleString(undefined, { maximumFractionDigits: 2 });
  }

  async function load() {
    var r = await request("/api/cart");

    if (r.status === 401) {
      location.replace(API.login);
      return;
    }

    if (!r.ok) {
      empty.classList.remove("hidden");
      content.classList.add("hidden");
      return;
    }

    render(r.data);
  }

  function render(cart) {
    rows.textContent = "";

    if (!cart.items.length) {
      empty.classList.remove("hidden");
      content.classList.add("hidden");
      return;
    }

    empty.classList.add("hidden");
    content.classList.remove("hidden");

    cart.items.forEach(function (item) {
      var node = rowTpl.content.cloneNode(true);
      node.querySelector(".row-name").textContent = item.productName;
      node.querySelector(".row-price").textContent = money(item.unitPrice);
      node.querySelector(".row-total").textContent = money(item.total);

      var qty = node.querySelector(".row-qty");
      qty.value = item.quantity;
      qty.addEventListener("change", async function () {
        var value = Number(qty.value);
        if (!value || value < 1) {
          load();
          return;
        }
        await request("/api/cart/items/" + item.id, {
          method: "PUT",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({ quantity: value })
        });
        load();
      });

      node.querySelector(".row-remove").addEventListener("click", async function () {
        await request("/api/cart/items/" + item.id, { method: "DELETE" });
        load();
      });

      rows.appendChild(node);
    });

    document.getElementById("sum-subtotal").textContent = money(cart.subtotal);
    document.getElementById("sum-total").textContent = money(cart.total);

    var discountRow = document.getElementById("discount-row");
    if (cart.discountPercentage > 0) {
      discountRow.classList.remove("hidden");
      document.getElementById("discount-label").textContent = "Discount (" + cart.discountPercentage + "%)";
      document.getElementById("sum-discount").textContent = "-" + money(cart.discountAmount);
    } else {
      discountRow.classList.add("hidden");
    }
  }

  await initApp(true);
  await load();
})();
