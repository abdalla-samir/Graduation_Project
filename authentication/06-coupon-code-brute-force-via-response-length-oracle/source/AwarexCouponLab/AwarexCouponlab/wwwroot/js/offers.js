(async function () {
  var box = document.getElementById("offers");
  var tpl = document.getElementById("offer-tpl");

  var r = await request("/api/offers");

  if (r.ok && r.data && r.data.length) {
    r.data.forEach(function (o) {
      var node = tpl.content.cloneNode(true);
      node.querySelector(".offer-code").textContent = o.code;
      node.querySelector(".offer-desc").textContent = o.discountPercentage + "% off your entire order.";
      node.querySelector(".offer-badge").textContent = o.discountPercentage + "% OFF";
      box.appendChild(node);
    });
  } else {
    box.innerHTML = '<div class="card"><p>No public offers are available right now.</p></div>';
  }

  initApp(false);
})();
