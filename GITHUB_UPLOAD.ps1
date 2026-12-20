# Velora Living - GitHub upload with separate, proper commits
# HOW TO USE (easy steps):
# 1. On github.com create a NEW EMPTY repository named VeloraLiving
#    (do NOT tick "Add a README file", no .gitignore, no license).
# 2. Copy its URL and paste it on the $RepoUrl line below,
#    replacing the placeholder. Example:
#    $RepoUrl = "https://github.com/YourName/VeloraLiving.git"
# 3. Put this file in the project root (the folder that contains VeloraLiving.sln).
# 4. Right-click this file > Run with PowerShell.
#    If you see a RED error about scripts being disabled:
#    open PowerShell in this folder and type these two lines:
#      Set-ExecutionPolicy -Scope Process Bypass
#      .\GITHUB_UPLOAD.ps1
#
# This makes 9 separate commits and pushes them to main.
# It stops safely if this folder is already a git repo.

$RepoUrl = "https://github.com/mianmuhammad3945-ops/VeloraLiving.git"

if ($RepoUrl -like "*PASTE-YOUR*") { Write-Host "First paste your GitHub repo URL at the top of this file." -ForegroundColor Red; exit 1 }
if (-not (Test-Path "VeloraLiving.sln")) { Write-Host "Run this from the project root (folder with VeloraLiving.sln)." -ForegroundColor Red; exit 1 }
if (Test-Path ".git") { Write-Host "This folder is already a git repo - stopping so nothing is overwritten. Tell Muse if you already uploaded." -ForegroundColor Yellow; exit 1 }
if (-not (Get-Command git -ErrorAction SilentlyContinue)) { Write-Host "Git is not installed. Install it from git-scm.com, then run again." -ForegroundColor Red; exit 1 }

git init -b main
git config user.name 2>$null; if ($LASTEXITCODE -ne 0) { $n = Read-Host "Your name for commits"; git config user.name $n }
git config user.email 2>$null; if ($LASTEXITCODE -ne 0) { $e = Read-Host "Your GitHub email"; git config user.email $e }

function Commit($msg, $paths) {
  foreach ($p in $paths) { if (Test-Path $p) { git add -- $p } }
  git diff --cached --quiet; if ($LASTEXITCODE -ne 0) { git commit -m $msg }
}

Commit "Initial project setup" @(".gitignore","VeloraLiving.sln","VeloraLiving/VeloraLiving.csproj","VeloraLiving/Program.cs","VeloraLiving/appsettings.json","VeloraLiving/appsettings.Development.json","VeloraLiving/Properties","VeloraLiving/Views/_ViewImports.cshtml","VeloraLiving/Views/_ViewStart.cshtml")
Commit "Add models, database context and EF Core migrations" @("VeloraLiving/Models","VeloraLiving/ViewModels","VeloraLiving/Data")
Commit "Add account and customer profile modules" @("VeloraLiving/Controllers/AccountController.cs","VeloraLiving/Controllers/ProfileController.cs","VeloraLiving/Views/Account","VeloraLiving/Views/Profile")
Commit "Add home, product catalog with real product photos and site layout" @("VeloraLiving/Controllers/HomeController.cs","VeloraLiving/Controllers/ProductsController.cs","VeloraLiving/Views/Home","VeloraLiving/Views/Products","VeloraLiving/Views/Shared","VeloraLiving/wwwroot")
Commit "Add cart, checkout and orders with COD" @("VeloraLiving/Controllers/CartController.cs","VeloraLiving/Controllers/CheckoutController.cs","VeloraLiving/Controllers/OrdersController.cs","VeloraLiving/Views/Cart","VeloraLiving/Views/Checkout","VeloraLiving/Views/Orders","VeloraLiving/Services")
Commit "Add admin dashboard, products, categories and reports" @("VeloraLiving/Controllers/AdminController.cs","VeloraLiving/Controllers/AdminProductsController.cs","VeloraLiving/Controllers/AdminCategoriesController.cs","VeloraLiving/Views/Admin","VeloraLiving/Views/AdminProducts","VeloraLiving/Views/AdminCategories")
Commit "Add unit tests for order pricing" @("VeloraLiving.Tests")
Commit "Add Docker and GitHub Actions CI/CD pipeline" @("Dockerfile","docker-compose.yml",".dockerignore",".env.example",".github")
Commit "Add README, viva notes and image sources" @("README.md","VIVA_NOTES.md","IMAGE_SOURCES.md")
git add -A; git diff --cached --quiet; if ($LASTEXITCODE -ne 0) { git commit -m "Final project files" }

git remote add origin $RepoUrl
git push -u origin main

Write-Host ""
Write-Host "Done. Your code is now on GitHub with 9 separate commits." -ForegroundColor Green
Write-Host "Next stage (CI/CD): open your repo on GitHub > Settings > Actions > General >" -ForegroundColor Green
Write-Host "Workflow permissions > Read and write permissions > Save." -ForegroundColor Green
Write-Host "Then open the Actions tab - CI-CD should run. Green tick = task 3 done, take its screenshot." -ForegroundColor Green
Write-Host "Any red error? Take a screenshot and send it to Muse." -ForegroundColor Green
