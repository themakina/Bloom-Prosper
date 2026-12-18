rem Befehle beim Start nicht im Fenster ausgeben.
@echo off
rem Startet nur diesen Spielaufruf mit Vulkan und Forward+. Der normale Start bleibt unveraendert.
start "" /D "%~dp0" "%~dp0BloomAndProsper.exe" --rendering-method forward_plus --rendering-driver vulkan
