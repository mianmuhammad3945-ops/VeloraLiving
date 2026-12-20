# Velora Living - FINISH GitHub upload (safe to run again)
#
# WHEN TO USE THIS FILE:
# - You ran GITHUB_UPLOAD.ps1, but your GitHub page is still empty, OR
# - GITHUB_UPLOAD.ps1 says "This folder is already a git repo", OR
# - The PowerShell window closed before you saw "Done".
#
# HOW TO USE (easy steps):
# 1. Put this file in the project root (same folder as VeloraLiving.sln).
# 2. Right-click this file > Run with PowerShell.
#    If you see a RED error about scripts being disabled:
#    open PowerShell in this folder and type these two lines:
#      Set-ExecutionPolicy -Scope Process Bypass
#      .\RESUME_UPLOAD.ps1
# 3. If GitHub login opens in the browser, login there.
# 4. Wait until it says Done.
#
# This file is safe to run more than once. It finishes any commits
# that are missing (still 9 proper separate commits in total),
# then pushes to your GitHub repository. It never deletes anything.

$RepoUrl = "https://github.com/mianmuhammad3945-ops/VeloraLiving.git"

if (-not (Test-Path "VeloraLiving.sln")) { Write-Host "Run this from the project root (folder with VeloraLiving.sln)." -ForegroundColor Red; exit 1 }
if (-not (Get-Command git -ErrorAction SilentlyContinue)) { Write-Host "Git is not installed. Install Git for Windows from git-scm.com (keep clicking Next), then run this file again." -ForegroundColor Red; exit 1 }
if (-not (Test-Path ".git")) { git init -b main }

git config user.name 2>$null; if ($LASTEXITCODE -ne 0) { $n = Read-Host "Your name for commits"; git config user.name $n }
git config user.email 2>$null; if ($LASTEXITCODE -ne 0) { $e = Read-Host "Your GitHub email"; git config user.email $e }

function Commit($msg, $paths) {
  foreach ($p in $paths) { if (Test-Path $p) { git add -- $p } }
  git diff --cached --quiet; if ($LASTEXITCODE -ne 0) { git commit -m $msg }
}

# Finish any missing commits. Groups that are already done are skipped by themselves.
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

git remote get-url origin 2>$null
if ($LASTEXITCODE -ne 0) { git remote add origin $RepoUrl } else { git remote set-url origin $RepoUrl }
git branch -M main

git push -u origin main
if ($LASTEXITCODE -ne 0) {
  Write-Host ""
  Write-Host "Push did not finish. Do not delete anything." -ForegroundColor Red
  Write-Host "Take a screenshot of this window and send it to Muse." -ForegroundColor Red
  exit 1
}

Write-Host ""
Write-Host "Done. Your code is now on GitHub." -ForegroundColor Green
Write-Host "Refresh your GitHub page - you should see your files and 9 commits." -ForegroundColor Green
Write-Host "Next stage (CI/CD): open your repo > Settings > Actions > General >" -ForegroundColor Green
Write-Host "Workflow permissions > Read and write permissions > Save." -ForegroundColor Green
Write-Host "Then open the Actions tab - CI-CD should run. Green tick = task 3 done, take its screenshot." -ForegroundColor Green
Write-Host "Any red error? Take a screenshot and send it to Muse." -ForegroundColor Green

Write-Host ""
Read-Host "Press Enter to close"
