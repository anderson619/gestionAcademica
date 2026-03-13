@echo off
REM Script to automate GitHub repository creation and code push
REM Author: Copilot
REM Usage: Run this after setting up GitHub CLI authentication

echo.
echo ========================================
echo GestionAcademica - GitHub Upload Script
echo ========================================
echo.

REM Check if gh (GitHub CLI) is available
where gh >nul 2>nul
if %errorlevel% neq 0 (
    echo ERROR: GitHub CLI (gh) not found!
    echo Please install it from: https://cli.github.com/
    echo Or use: winget install GitHub.cli
    pause
    exit /b 1
)

echo [1/5] Authenticating with GitHub...
gh auth status >nul 2>nul
if %errorlevel% neq 0 (
    echo Please authenticate with GitHub:
    gh auth login
)

echo.
echo [2/5] Creating repository on GitHub...
gh repo create gestionAcademica ^
    --source=. ^
    --remote=origin ^
    --public ^
    --push

if %errorlevel% neq 0 (
    echo ERROR: Failed to create repository or push code
    echo Try manually creating the repo at: https://github.com/new
    pause
    exit /b 1
)

echo.
echo [3/5] Verifying repository...
gh repo view anderson619/gestionAcademica

echo.
echo [4/5] Displaying repository URL...
echo Repository URL: https://github.com/anderson619/gestionAcademica

echo.
echo ========================================
echo SUCCESS! Your project is now on GitHub!
echo ========================================
echo.
echo Next steps:
echo 1. Visit: https://github.com/anderson619/gestionAcademica
echo 2. Check the README, code, and documentation
echo 3. Invite collaborators if needed
echo 4. Start developing with your team!
echo.
pause
