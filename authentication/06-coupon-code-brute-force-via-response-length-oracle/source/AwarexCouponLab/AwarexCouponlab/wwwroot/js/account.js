(async function () {
  function money(v) {
    return "$" + Number(v).toLocaleString(undefined, { maximumFractionDigits: 2 });
  }

  await initApp(true);

  var r = await request("/account");
  if (!r.ok) {
    location.replace(API.login);
    return;
  }

  document.getElementById("acc-name").textContent = r.data.name;
  document.getElementById("acc-username").textContent = r.data.username;
  document.getElementById("acc-email").textContent = r.data.email;

  var orders = await request("/api/orders");
  var wrap = document.getElementById("orders-wrap");
  var empty = document.getElementById("orders-empty");
  var body = document.getElementById("orders");
  var tpl = document.getElementById("order-row");

  if (!orders.ok || !orders.data.length) {
    empty.classList.remove("hidden");
    return;
  }

  wrap.classList.remove("hidden");
  body.textContent = "";

  orders.data.forEach(function (o) {
    var node = tpl.content.cloneNode(true);
    node.querySelector(".row-id").textContent = String(o.id).slice(0, 8);
    node.querySelector(".row-date").textContent = new Date(o.createdAt).toLocaleDateString();
    node.querySelector(".row-total").textContent = money(o.total);
    node.querySelector(".row-status").textContent = o.status;
    node.querySelector(".row-link").setAttribute("href", "./order.html?id=" + o.id);
    body.appendChild(node);
  });
})();
