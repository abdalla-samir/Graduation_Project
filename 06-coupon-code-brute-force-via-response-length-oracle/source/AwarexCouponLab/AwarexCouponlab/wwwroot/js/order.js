(async function () {
  var id = new URLSearchParams(location.search).get("id");
  if (!id) {
    location.replace("./account.html");
    return;
  }

  function money(v) {
    return "$" + Number(v).toLocaleString(undefined, { maximumFractionDigits: 2 });
  }

  var me = await initApp(true);
  if (!me) return;

  var r = await request("/api/orders/" + encodeURIComponent(id));
  var loading = document.getElementById("loading");

  if (r.status === 401) {
    location.replace(API.login);
    return;
  }

  if (!r.ok) {
    loading.textContent = "Order not found.";
    return;
  }

  var order = r.data;
  var tpl = document.getElementById("order-item");
  var body = document.getElementById("order-items");
  body.textContent = "";

  order.items.forEach(function (item) {
    var node = tpl.content.cloneNode(true);
    node.querySelector(".oi-name").textContent = item.productName;
    node.querySelector(".oi-price").textContent = money(item.unitPrice);
    node.querySelector(".oi-qty").textContent = item.quantity;
    node.querySelector(".oi-total").textContent = money(item.total);
    body.appendChild(node);
  });

  document.getElementById("order-id").textContent = "Order " + order.id;
  document.getElementById("order-date").textContent = "Placed " + new Date(order.createdAt).toLocaleString();
  document.getElementById("order-status").textContent = order.status;
  document.getElementById("order-subtotal").textContent = money(order.subtotal);
  document.getElementById("order-discount").textContent = "-" + money(order.discountAmount);
  document.getElementById("order-total").textContent = money(order.total);
  document.getElementById("order-coupon").textContent = order.appliedCoupon || "None";

  if (order.discountAmount > 0) {
    document.getElementById("order-discount-row").classList.remove("hidden");
  }

  if (order.flag) {
    var panel = document.getElementById("flag-panel");
    panel.classList.remove("hidden");
    document.getElementById("order-flag").textContent = order.flag;
  }

  loading.classList.add("hidden");
  document.getElementById("order-content").classList.remove("hidden");
})();
