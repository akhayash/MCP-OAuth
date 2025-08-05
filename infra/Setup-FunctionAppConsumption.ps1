<#
.SYNOPSIS
  消費 (Y1) プランで Azure Functions (dotnet) をデプロイするワンショットスクリプト

.PARAMETER ResourceGroup
  リソースグループ名 (既存でも可)

.PARAMETER Location
  リージョン (既定: japaneast)

.PARAMETER Prefix
  ストレージ / Function App 名の接頭辞
#>
param(
    [string]$ResourceGroup = "rg-mcp-poc",
    [string]$Location      = "japaneast",
    [string]$Prefix        = "mcpdemo"
)

$rand    = Get-Random -Maximum 9999
$saName  = "$($Prefix)sa$rand".ToLower()
$funcApp = "$($Prefix)-func$rand"

Write-Host ">> RG  : $ResourceGroup"
Write-Host ">> LOC : $Location"
Write-Host ">> SA  : $saName"
Write-Host ">> FUNC: $funcApp"

# 1. リソースグループ
# az group create -n $ResourceGroup -l $Location | Out-Null

# 2. ストレージアカウント
az storage account create `
   --name $saName `
   --resource-group $ResourceGroup `
   --location $Location `
   --sku Standard_LRS | Out-Null

# 3. Function App (Consumption / Windows / .NET 8)
az functionapp create `
   --name $funcApp `
   --resource-group $ResourceGroup `
   --storage-account $saName `
   --consumption-plan-location $Location `
   --functions-version 4 `
   --runtime dotnet `
   --output table

# 4. URL 確認 (まだコードをデプロイしていない場合は 404 になります)
$defaultHost = az functionapp show -g $ResourceGroup -n $funcApp --query defaultHostName -o tsv
Write-Host "`n[Done]  https://$defaultHost"
