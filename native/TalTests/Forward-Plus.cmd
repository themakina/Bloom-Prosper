@echo off
rem Optional Vulkan renderer for this launch only. The normal EXE stays on Compatibility.
start "" /D "%~dp0" "%~dp0BloomAndProsper.exe" --rendering-method forward_plus --rendering-driver vulkan
