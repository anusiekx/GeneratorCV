@echo off
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /out:GeneratorCV.exe Program.cs
if errorlevel 1 (
    echo Blad kompilacji!
    pause
    exit /b 1
)
echo Kompilacja zakonczona sukcesem: GeneratorCV.exe
