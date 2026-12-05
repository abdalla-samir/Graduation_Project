const fs = require("fs");
const path = require("path");

const root = __dirname;
const out = path.join(root, "wwwroot", "source");

const files = [
  ["Program.cs", "Program.cs"],
  ["Controllers/AuthController.cs", "AuthController.cs"],
  ["Controllers/EmailController.cs", "EmailController.cs"],
  ["Controllers/ProfileController.cs", "ProfileController.cs"],
  ["Controllers/ForumController.cs", "ForumController.cs"],
  ["Controllers/AdminController.cs", "AdminController.cs"],
  ["Controllers/LabController.cs", "LabController.cs"],
  ["Services/AuthService.cs", "AuthService.cs"],
  ["Services/LabService.cs", "LabService.cs"],
  ["Data/LabDataStore.cs", "LabDataStore.cs"],
  ["Models/Entities.cs", "Entities.cs"]
];

fs.mkdirSync(out, { recursive: true });

files.forEach(function (pair) {
  var text = fs.readFileSync(path.join(root, pair[0]), "utf8").replace(/^\uFEFF/, "").replace(/\r\n/g, "\n");
  text = text
    .split("\n")
    .filter(function (line) {
      return !/Intentionally vulnerable|\/\/\s*BUG/i.test(line);
    })
    .join("\n")
    .replace(/AWAREX\{[^}]*\}/g, "LAB{...}")
    .replace(/Bot-Local-Only-2026!/g, "REDACTED");
  fs.writeFileSync(path.join(out, pair[1] + ".txt"), text);
});

console.log("source files written to wwwroot/source");
