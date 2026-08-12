# copy paste following command into poweershell:
# ./tree.ps1
$output = "directory-tree.md"


function Write-Tree {
    param(
        [string]$path,
        [string]$prefix = ""
    )

    $items = Get-ChildItem $path | Where-Object { $_.PSIsContainer -or $_.Extension -eq ".cs" } | Sort-Object Name

    for ($i = 0; $i -lt $items.Count; $i++) {
        $item = $items[$i]
        $isLast = ($i -eq $items.Count - 1)

        # 0x251C = ├──
        # 0x2514 = └──
        # 0x2500 = ─
        if ($isLast) {
            $branch = "$([char]0x2514)$([char]0x2500)$([char]0x2500) "
        } else {
            $branch = "$([char]0x251C)$([char]0x2500)$([char]0x2500) "
        }

        $displayName = $item.Name
        if ($item.PSIsContainer) {
            $displayName += "/"
        }

        Add-Content $output "$prefix$branch$displayName" -Encoding UTF8

        if ($item.PSIsContainer) {
            # 0x2502 = │
            if ($isLast) {
                $newPrefix = "$prefix    "
            } else {
                $newPrefix = "$prefix$([char]0x2502)   "
            }

            Write-Tree -path $item.FullName -prefix $newPrefix
        }
    }
}


if (Test-Path $output) {
    Remove-Item $output
}


$startDate = [datetimeoffset]"2025-03-31T23:54:31+02:00"
$repoAge = [datetimeoffset]::Now - $startDate


$csFiles = @(Get-ChildItem -Path "." -Filter "*.cs" -Recurse -File)
$fileCount = $csFiles.Count


$loc = 0
if ($fileCount -gt 0) {
    $loc = ($csFiles | Get-Content | Measure-Object -Line).Lines
}

$averageFileLoc = 0
$largestScriptLoc = 0
$largestScriptName = ""
$largestClassLoc = 0
$largestClassName = ""

if ($fileCount -gt 0) {
    $averageFileLoc = [math]::Round($loc / $fileCount)

    foreach ($file in $csFiles) {
        $lines = Get-Content $file.FullName
        $currentFileLoc = $lines.Count

        if ($currentFileLoc -gt $largestScriptLoc) {
            $largestScriptLoc = $currentFileLoc
            $largestScriptName = $file.Name
        }

        $inClass = $false
        $currentClassLines = 0
        $braceCount = 0
        $tempClassName = ""

        foreach ($line in $lines) {
            if (-not $inClass -and $line -match 'class\s+(\w+)') {
                $inClass = $true
                $tempClassName = $matches[1]
                $currentClassLines = 0
                $braceCount = 0
            }

            if ($inClass) {
                $currentClassLines++

                $braceCount += ([regex]::Matches($line, '\{')).Count
                $braceCount -= ([regex]::Matches($line, '\}')).Count

                if ($braceCount -le 0 -and $currentClassLines -gt 2) {
                    $inClass = $false
                    if ($currentClassLines -gt $largestClassLoc) {
                        $largestClassLoc = $currentClassLines
                        $largestClassName = $tempClassName
                    }
                }
            }
        }
    }
}

Add-Content $output "Project:" -Encoding UTF8
Add-Content $output "- Title: Detachment Echo" -Encoding UTF8
Add-Content $output "- Development Age: $($repoAge.Days) days, $($repoAge.Hours) hours" -Encoding UTF8
Add-Content $output "" -Encoding UTF8  # empty line


Add-Content $output "Codebase Size:" -Encoding UTF8
Add-Content $output "- C# Files: $fileCount" -Encoding UTF8
Add-Content $output "- Lines of Code: $($loc.ToString("N0"))" -Encoding UTF8
Add-Content $output "" -Encoding UTF8  # empty line

Add-Content $output "Code Metrics:" -Encoding UTF8
if ($fileCount -gt 0) {
    Add-Content $output "- Average File Size: $averageFileLoc lines" -Encoding UTF8
    Add-Content $output "- Largest Script: $largestScriptName ($largestScriptLoc lines)" -Encoding UTF8
    Add-Content $output "- Largest Class: $largestClassName ($largestClassLoc lines)" -Encoding UTF8
}
Add-Content $output "" -Encoding UTF8  # empty line

Add-Content $output "src/" -Encoding UTF8
Write-Tree -path "." -prefix ""

Write-Host "Success! Tree exported to $output"
