param([switch]$Check)
$ErrorActionPreference="Stop"
Set-Location "$PSScriptRoot\.."
[Environment]::CurrentDirectory=(Get-Location).Path
Add-Type -AssemblyName PresentationFramework,PresentationCore,WindowsBase,System.Xaml,System.Web.Extensions
$refs=@("System.dll","System.Core.dll","System.Web.Extensions.dll","System.Xaml.dll",[Windows.Window].Assembly.Location,[Windows.Media.Brush].Assembly.Location,[Windows.DependencyObject].Assembly.Location)
Add-Type -TypeDefinition (Get-Content -Raw -Encoding UTF8 "$PSScriptRoot\Windows.cs") -ReferencedAssemblies $refs
if($Check){exit [Finora]::Main(@("--check"))}
exit [Finora]::Main(@())

