param([string]$SoftwareRoot = (Join-Path $PSScriptRoot '../../../neo-bpsys-wpf'))
$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$software = (Resolve-Path -LiteralPath $SoftwareRoot).Path
$capture = Join-Path $repo '.capture'
$overlay = Join-Path $capture 'build-overlay'
New-Item -ItemType Directory -Force -Path $overlay | Out-Null
$source = Get-Content -LiteralPath (Join-Path $software 'neo-bpsys-wpf.Core/AppConstants.cs') -Raw
$replacements = @{
 'Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), AppName)' = 'Path.Combine(PromoDataRoot, "AppData")'
 'Path.combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), AppName)' = 'Path.Combine(PromoDataRoot, "Documents")'
 'Path.Combine(Path.GetTempPath(), AppName)' = 'Path.Combine(PromoDataRoot, "Temp")'
}
foreach ($entry in $replacements.GetEnumerator()) {
    # The ordinal-ignore-case match accommodates the spelling of Path.Combine only.
    $pattern = [regex]::Escape($entry.Key)
    $matchesFound = [regex]::Matches($source, $pattern, 'IgnoreCase')
    if ($matchesFound.Count -ne 1) { throw "Expected exactly one path expression: $($entry.Key)" }
    $source = [regex]::Replace($source, $pattern, $entry.Value, 'IgnoreCase')
}
$source = $source.Replace('    #region Paths', @'
    private static string PromoDataRoot => Path.GetFullPath(
        Environment.GetEnvironmentVariable("NEO_PROMO_DATA_ROOT")
        ?? throw new InvalidOperationException("Launch this capture build through PromoCapture with an isolated data root."));
    #region Paths
'@)
$sourcePath = Join-Path $overlay 'AppConstants.cs'
Set-Content -LiteralPath $sourcePath -Value $source -Encoding utf8
$associationSource = Get-Content -LiteralPath (Join-Path $software 'neo-bpsys-wpf/Services/BpuiFileAssociationService.cs') -Raw
$associationSource = $associationSource.Replace('public void EnsureAssociationState(bool shouldAssociate)', 'public void EnsureAssociationState(bool shouldAssociate)')
$associationPattern = 'public void EnsureAssociationState\(bool shouldAssociate\)\s*\{'
if ([regex]::Matches($associationSource, $associationPattern).Count -ne 1) { throw 'Association source contract changed' }
$associationSource = [regex]::Replace($associationSource, $associationPattern, 'public void EnsureAssociationState(bool shouldAssociate) { if (Environment.GetEnvironmentVariable("NEO_PROMO_DATA_ROOT") != null) return;')
Set-Content -LiteralPath (Join-Path $overlay 'BpuiFileAssociationService.cs') -Value $associationSource -Encoding utf8
$moduleSource = Get-Content -LiteralPath (Join-Path $software 'neo-bpsys-wpf/Services/SmartBpModule/SmartBpModuleManager.cs') -Raw
$moduleSource = $moduleSource.Replace('Software\neo-bpsys-wpf\SmartBpModule', 'Software\neo-bpsys-wpf-PromoCapture\SmartBpModule')
$moduleSource = $moduleSource.Replace('Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "neo-bpsys-wpf", "Components", "SmartBpModule")', 'Path.Combine(AppConstants.AppDataPath, "Components", "SmartBpModule")')
Set-Content -LiteralPath (Join-Path $overlay 'SmartBpModuleManager.cs') -Value $moduleSource -Encoding utf8
$escapedSourcePath = [System.Security.SecurityElement]::Escape($sourcePath)
$escapedOverlay = [System.Security.SecurityElement]::Escape($overlay)
$targets = @"
<Project>
  <Target Name="PromoReplacePaths" BeforeTargets="CoreCompile" Condition="'`$(MSBuildProjectName)' == 'neo-bpsys-wpf.Core'">
    <ItemGroup><Compile Remove="AppConstants.cs" /><Compile Include="$escapedSourcePath" /></ItemGroup>
  </Target>
  <Target Name="PromoIsolateHostIntegration" BeforeTargets="CoreCompile" Condition="'`$(MSBuildProjectName)' == 'neo-bpsys-wpf' Or `$([System.String]::Copy('`$(MSBuildProjectName)').StartsWith('neo-bpsys-wpf_'))">
    <ItemGroup>
      <Compile Remove="Services\BpuiFileAssociationService.cs;Services\SmartBpModule\SmartBpModuleManager.cs" />
      <Compile Include="$escapedOverlay\BpuiFileAssociationService.cs;$escapedOverlay\SmartBpModuleManager.cs" />
    </ItemGroup>
  </Target>
  <Target Name="PromoSkipBuiltinPlugins" BeforeTargets="BuildBuiltinPlugins">
    <ItemGroup><BuiltinPlugin Remove="@(BuiltinPlugin)" /></ItemGroup>
  </Target>
</Project>
"@
$targetsPath = Join-Path $overlay 'Promo.targets'
Set-Content -LiteralPath $targetsPath -Value $targets -Encoding utf8
& dotnet publish (Join-Path $software 'neo-bpsys-wpf/neo-bpsys-wpf.csproj') -c Preview -o (Join-Path $capture 'runtime') "-p:CustomAfterMicrosoftCommonTargets=$targetsPath" '-p:UseArtifactsOutput=true' "-p:ArtifactsPath=$(Join-Path $capture 'artifacts')" '-p:WebRendererSkipWebBuild=true' --nologo
if ($LASTEXITCODE -ne 0) { throw 'Isolated software build failed' }
$runtime = Join-Path $capture 'runtime'
@{
    isolatedPaths = $true
    sourceRoot = $software
    sourceCommit = (& git -C $software rev-parse HEAD)
    coreSha256 = (Get-FileHash -LiteralPath (Join-Path $runtime 'neo-bpsys-wpf.Core.dll') -Algorithm SHA256).Hash
    builtAt = [DateTimeOffset]::Now.ToString('O')
} | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $runtime 'promo-runtime.json') -Encoding utf8
