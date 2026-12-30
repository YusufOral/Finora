$ErrorActionPreference="Stop"
Set-Location "$PSScriptRoot\.."
$fx="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
& "$fx\csc.exe" /nologo /target:winexe /codepage:65001 /out:Finora.exe /reference:System.Web.Extensions.dll "/reference:$fx\WPF\WindowsBase.dll" "/reference:$fx\WPF\PresentationCore.dll" "/reference:$fx\WPF\PresentationFramework.dll" /reference:System.Xaml.dll desktop\Windows.cs
exit $LASTEXITCODE

