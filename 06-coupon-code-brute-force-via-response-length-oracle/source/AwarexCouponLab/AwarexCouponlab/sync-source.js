const fs = require("fs");
const path = require("path");

const root = __dirname;
const out = path.join(root, "wwwroot", "source");

const files = [
  ["Controllers/couponcontroller.cs", "CouponController.cs"],
  ["services/couponservice.cs", "CouponService.cs"],
  ["services/checkoutservice.cs", "CheckoutService.cs"],
  ["Controllers/ordercontroller.cs", "OrderController.cs"],
  ["Controllers/authcontroller.cs", "AuthController.cs"],
  ["labstorage/labdata.cs", "LabData.cs"],
  ["Program.cs", "Program.cs"]
];

fs.mkdirSync(out, { recursive: true });

files.forEach(function (pair) {
  var text = fs.readFileSync(path.join(root, pair[0]), "utf8").replace(/^﻿/, "").replace(/\r\n/g, "\n");
  text = text
    .replace(/SHOPLY-\d{4}/g, "SHOPLY-XXXX")
    .replace(/FLAG\{[^}]*\}/g, "FLAG{...}");
  fs.writeFileSync(path.join(out, pair[1] + ".txt"), text);
});

console.log("source files written to wwwroot/source");
