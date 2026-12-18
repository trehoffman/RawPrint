# Post-build step for Setup1: makes an upgrade remove the old version before installing the new one.
#
# Visual Studio Installer Projects schedule RemoveExistingProducts at the end of the install
# (just before InstallFinalize). The new version's custom action then registers the "RAW Print"
# service while the old version's service still exists, which fails and rolls the install back.
# Moving RemoveExistingProducts to just after InstallInitialize uninstalls the old version,
# service included, first.
#
# Usage: powershell -NoProfile -ExecutionPolicy Bypass -File FixUpgradeSequence.ps1 <path to .msi>

param(
    [Parameter(Mandatory = $true)]
    [string]$MsiPath
)

$ErrorActionPreference = 'Stop'

$NewSequence = 1525          # InstallInitialize is 1500; the next action is at 1550
$msiOpenDatabaseModeTransact = 1

# Returns the first column of the first row, or $null. Every other call is voided,
# because anything a PowerShell function leaves uncaptured becomes part of its return value.
function Get-SingleValue($database, $sql) {
    $view = $database.OpenView($sql)
    [void]$view.Execute()
    $record = $view.Fetch()
    $value = if ($record) { $record.StringData(1) } else { $null }
    [void]$view.Close()
    return $value
}

$installer = New-Object -ComObject WindowsInstaller.Installer
$database = $installer.OpenDatabase($MsiPath, $msiOpenDatabaseModeTransact)

$initialize = Get-SingleValue $database "SELECT Sequence FROM InstallExecuteSequence WHERE Action = 'InstallInitialize'"
$current = Get-SingleValue $database "SELECT Sequence FROM InstallExecuteSequence WHERE Action = 'RemoveExistingProducts'"
if (-not $current) {
    Write-Error "RemoveExistingProducts is not in $MsiPath. Is RemovePreviousVersions turned on in Setup1?"
}
$taken = Get-SingleValue $database "SELECT Action FROM InstallExecuteSequence WHERE Sequence = $NewSequence"
if ($taken -and $taken -ne 'RemoveExistingProducts') {
    Write-Error "Sequence $NewSequence is already used by $taken in $MsiPath."
}
if ([int]$initialize -ge $NewSequence) {
    Write-Error "InstallInitialize is at $initialize, not before $NewSequence, in $MsiPath."
}

$view = $database.OpenView("UPDATE InstallExecuteSequence SET Sequence = $NewSequence WHERE Action = 'RemoveExistingProducts'")
[void]$view.Execute()
[void]$view.Close()
[void]$database.Commit()

Write-Host "FixUpgradeSequence: moved RemoveExistingProducts from $current to $NewSequence in $MsiPath"
