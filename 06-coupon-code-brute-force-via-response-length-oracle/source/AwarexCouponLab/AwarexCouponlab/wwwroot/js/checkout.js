(async function () {
  var itemsBody = document.getElementById("co-items");
  var itemTpl = document.getElementById("co-item");
  var empty = document.getElementById("empty");
  var content = document.getElementById("checkout-content");
  var couponMsg = document.getElementById("coupon-msg");
  var orderMsg = document.getElementById("order-msg");

  function money(v) {
    return "$" + Number(v).toLocaleString(undefined, { maximumFractionDigits: 2 });
  }

  function setTotals(t) {
    document.getElementById("co-subtotal").textContent = money(t.subtotal);
    document.getElementById("co-total").textContent = money(t.total);

    var discountRow = document.getElementById("co-discount-row");
    if (t.discountPercentage > 0) {
      discountRow.classList.remove("hidden");
      document.getElementById("co-discount-label").textContent = "Discount (" + t.discountPercentage + "%)";
      document.getElementById("co-discount").textContent = "-" + money(t.discountAmount);
    } else {
      discountRow.classList.add("hidden");
    }

    var couponEl = document.getElementById("co-coupon");
    couponEl.textContent = t.appliedCoupon ? "Applied: " + t.appliedCoupon : "No coupon applied";
  }

  async function load() {
    var r = await request("/api/cart");

    if (r.status === 401) {
      location.replace(API.login);
      return;
    }

    if (!r.ok || !r.data.items.length) {
      empty.classList.remove("hidden");
      content.classList.add("hidden");
      return;
    }

    empty.classList.add("hidden");
    content.classList.remove("hidden");

    itemsBody.textContent = "";
    r.data.items.forEach(function (item) {
      var node = itemTpl.content.cloneNode(true);
      node.querySelector(".co-name").textContent = item.productName + " x" + item.quantity;
      node.querySelector(".co-total").textContent = money(item.total);
      itemsBody.appendChild(node);
    });

    setTotals(r.data);
  }

  document.getElementById("coupon-form").addEventListener("submit", async function (e) {
    e.preventDefault();
    couponMsg.classList.remove("hidden");

    var code = document.getElementById("coupon-code").value;
    var r = await postJson("/api/apply-coupon", { code: code });

    if (r.ok && r.data && r.data.success) {
      showMsg(couponMsg, "Coupon " + r.data.appliedCoupon + " applied: " + r.data.discountPercentage + "% off.", "ok");
      setTotals(r.data);
      return;
    }

    showMsg(couponMsg, errorText(r, "Coupon could not be applied."), "error");
  });

  document.getElementById("place-order").addEventListener("click", async function (e) {
    var b = e.currentTarget;
    b.disabled = true;

    var r = await request("/api/checkout", { method: "POST" });
    b.disabled = false;

    if (r.ok && r.data && r.data.order) {
      location.href = "./order.html?id=" + r.data.order.id;
      return;
    }

    orderMsg.classList.remove("hidden");
    showMsg(orderMsg, errorText(r, "Checkout could not be completed."), "error");
  });

  await initApp(true);
  await load();
})();
