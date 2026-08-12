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


$csFiles = @(Get-ChildItem -Path "." -Filter "*.cs" -Recurse -File)
$fileCount = $csFiles.Count

$loc = 0
if ($fileCount -gt 0) {
    $loc = ($csFiles | Get-Content | Measure-Object -Line).Lines
}


Add-Content $output "src/" -Encoding UTF8
Write-Tree -path "." -prefix ""

Write-Host "Success! Tree exported to $output"
