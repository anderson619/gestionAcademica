#!/usr/bin/env pwsh
# GestionAcademica - GitHub Upload Script (PowerShell version)
# This script helps you push your local repository to GitHub

Write-Host "`n" -ForegroundColor Cyan
Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host "  GestionAcademica - Subir a GitHub (PowerShell Script)" -ForegroundColor Cyan
Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host ""

# Get the project directory
$projectDir = Split-Path -Parent $MyInvocation.MyCommand.Path

Write-Host "[PASO 1] Verificando repositorio local..." -ForegroundColor Yellow
cd $projectDir
$gitStatus = git status 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: No se encontró repositorio Git" -ForegroundColor Red
    Write-Host "Asegúrate de estar en el directorio correcto del proyecto" -ForegroundColor Red
    exit 1
}

Write-Host "✓ Repositorio local encontrado" -ForegroundColor Green
Write-Host ""

Write-Host "[PASO 2] Estado del repositorio:" -ForegroundColor Yellow
git log --oneline -2
Write-Host ""

Write-Host "[PASO 3] Verificando remoto de GitHub..." -ForegroundColor Yellow
$remoteUrl = git remote get-url origin 2>&1
if ($remoteUrl -match "github.com") {
    Write-Host "✓ Remote configurado: $remoteUrl" -ForegroundColor Green
} else {
    Write-Host "Advertencia: El remote podría no estar configurado correctamente" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host "  INSTRUCCIONES PARA SUBIR A GITHUB" -ForegroundColor Cyan
Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "PASO 1: Crea el repositorio en GitHub" -ForegroundColor Cyan
Write-Host "  1. Abre: https://github.com/new" -ForegroundColor White
Write-Host "  2. Nombre del repo: gestionAcademica" -ForegroundColor White
Write-Host "  3. Selecciona: Public" -ForegroundColor White
Write-Host "  4. NO marques 'Add a README file'" -ForegroundColor White
Write-Host "  5. Haz clic en 'Create repository'" -ForegroundColor White
Write-Host ""

Write-Host "PASO 2: Ejecuta este comando para subir:" -ForegroundColor Cyan
Write-Host "  git push -u origin master" -ForegroundColor White
Write-Host ""

Write-Host "PASO 3: Ingresa tus credenciales:" -ForegroundColor Cyan
Write-Host "  Usuario: anderson619" -ForegroundColor White
Write-Host "  Contraseña: Tu Personal Access Token" -ForegroundColor White
Write-Host "  (Genera uno en: https://github.com/settings/tokens)" -ForegroundColor White
Write-Host ""

Write-Host "==========================================================" -ForegroundColor Cyan

# Ask if user wants to push now
Write-Host ""
Write-Host "¿Deseas intentar hacer el push ahora?" -ForegroundColor Cyan
$response = Read-Host "Escribe 'si' para continuar o 'no' para salir"

if ($response -eq 'si') {
    Write-Host ""
    Write-Host "Intentando push a GitHub..." -ForegroundColor Yellow
    Write-Host ""
    git push -u origin master
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host ""
        Write-Host "==========================================================" -ForegroundColor Green
        Write-Host "  ✓ ¡ÉXITO! Tu proyecto está en GitHub" -ForegroundColor Green
        Write-Host "==========================================================" -ForegroundColor Green
        Write-Host ""
        Write-Host "URL del repositorio:" -ForegroundColor Cyan
        Write-Host "https://github.com/anderson619/gestionAcademica" -ForegroundColor Green
        Write-Host ""
        Write-Host "Próximos pasos:" -ForegroundColor Yellow
        Write-Host "1. Visita tu repositorio en GitHub" -ForegroundColor White
        Write-Host "2. Verifica que todos los archivos estén presentes" -ForegroundColor White
        Write-Host "3. Revisa el README.md" -ForegroundColor White
        Write-Host "4. Invita colaboradores si es necesario" -ForegroundColor White
        Write-Host ""
    } else {
        Write-Host ""
        Write-Host "ERROR: El push falló" -ForegroundColor Red
        Write-Host "Posibles causas:" -ForegroundColor Yellow
        Write-Host "  - El repositorio aún no existe en GitHub" -ForegroundColor White
        Write-Host "  - Credenciales incorrectas" -ForegroundColor White
        Write-Host "  - Problemas de conexión" -ForegroundColor White
        Write-Host ""
        Write-Host "Solución:" -ForegroundColor Yellow
        Write-Host "  1. Asegúrate de crear el repo en: https://github.com/new" -ForegroundColor White
        Write-Host "  2. Usa un Personal Access Token, no tu contraseña de GitHub" -ForegroundColor White
        Write-Host ""
    }
} else {
    Write-Host ""
    Write-Host "Ok, cuando estés listo ejecuta nuevamente este script o usa:" -ForegroundColor Yellow
    Write-Host "  git push -u origin master" -ForegroundColor White
    Write-Host ""
}

Write-Host "==========================================================" -ForegroundColor Cyan
Read-Host "Presiona Enter para cerrar"
