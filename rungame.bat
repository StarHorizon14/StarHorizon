@echo off
chcp 65001 > nul
setlocal
cd /d "%~dp0"

:Menu
echo.
echo ============================================
echo  Сборка и запуск сервер и клиент:
echo   1  - Debug
echo   2  - Release
echo   3  - Tools
echo  Быстрый запуск:
echo   4  - Сервер + клиент
echo   5  - Сервер
echo   6  - Клиент
echo  Только сборка:
echo   7  - Debug
echo   8  - Release
echo   9  - Tools
echo  Тесты:
echo   10 - Юнит-тесты
echo   11 - Интеграционные тесты
echo   12 - YAML-линтер
echo  Прочее:
echo   13 - Обновить движок
echo   0  - Выход
echo ============================================

:Choose
set "choice="
set /p choice="Выберите что сделать: "
if "%choice%"=="1"  call :BuildRun Debug   & goto Menu
if "%choice%"=="2"  call :BuildRun Release & goto Menu
if "%choice%"=="3"  call :BuildRun Tools   & goto Menu
if "%choice%"=="4"  call :RunServer & call :RunClient & goto Menu
if "%choice%"=="5"  call :RunServer & goto Menu
if "%choice%"=="6"  call :RunClient & goto Menu
if "%choice%"=="7"  call :Build Debug   & goto Menu
if "%choice%"=="8"  call :Build Release & goto Menu
if "%choice%"=="9"  call :Build Tools   & goto Menu
if "%choice%"=="10" call :Tests Content.Tests & goto Menu
if "%choice%"=="11" call :Tests Content.IntegrationTests "NUnit.MapWarningTo=Failed" & goto Menu
if "%choice%"=="12" call :YamlLinter & goto Menu
if "%choice%"=="13" call :UpdateEngine & goto Menu
if "%choice%"=="0"  goto End
echo Неверное действие. Выберите число от 0 до 13.
goto Choose

rem ---------- Подпрограммы ----------

:Build
echo Сборка %1 версии...
dotnet build --configuration %1 --property WarningLevel=0
if errorlevel 1 (
    echo Сборка %1 завершилась с ошибкой.
    exit /b 1
)
echo Сборка %1 завершена.
exit /b 0

:BuildRun
call :Build %1
if errorlevel 1 exit /b 1
echo Запуск %1 версии...
start "SERVER" cmd /c "dotnet run --project Content.Server --configuration %1 --no-build & pause"
start "CLIENT" cmd /c "dotnet run --project Content.Client --configuration %1 --no-build & pause"
exit /b 0

:RunServer
echo Запуск сервера без сборки...
start "SERVER" cmd /c "dotnet run --project Content.Server --no-build & pause"
exit /b 0

:RunClient
echo Запуск клиента без сборки...
start "CLIENT" cmd /c "dotnet run --project Content.Client --no-build & pause"
exit /b 0

:Tests
if not exist Scripts\logs mkdir Scripts\logs
set "log=Scripts\logs\%1.log"
echo Запуск %1, лог: %log%
dotnet test %1/%1.csproj -c DebugOpt -- NUnit.ConsoleOut=0 %~2 > "%log%"
if errorlevel 1 (echo Тесты провалились, смотрите %log%) else (echo Тесты пройдены.)
exit /b 0

:YamlLinter
if not exist Scripts\logs mkdir Scripts\logs
set "log=Scripts\logs\Content.YAMLLinter.log"
echo Запуск YAML-линтера, лог: %log%
dotnet run --project Content.YAMLLinter/Content.YAMLLinter.csproj -c DebugOpt > "%log%"
if errorlevel 1 (echo Линтер нашёл ошибки, смотрите %log%) else (echo Ошибок в YAML не найдено.)
exit /b 0

:UpdateEngine
echo Обновление движка...
git submodule update --init --recursive
exit /b 0

:End
endlocal
