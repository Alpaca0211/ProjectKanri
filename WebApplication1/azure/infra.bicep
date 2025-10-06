// Azure App Service (Linux) + (Option) Azure SQL logical skeleton
param location string = resourceGroup().location
param appServicePlanName string = 'proj-mgr-plan'
param webAppName string
param skuName string = 'B1'
param enableAzureSql bool = false
param sqlServerName string = 'pm-sql-${uniqueString(resourceGroup().id)}'
param sqlAdminUser string = 'sqladminuser'
@secure()
param sqlAdminPassword string = ''
param sqlDbName string = 'ProjectManagerDb'

resource plan 'Microsoft.Web/serverfarms@2022-09-01' = {
  name: appServicePlanName
  location: location
  sku: {
    name: skuName
    tier: 'Basic'
    size: skuName
  }
  properties: {
    reserved: true // Linux
  }
}

var appSettingsBase = [
  {
    name: 'ASPNETCORE_ENVIRONMENT'
    value: 'Production'
  }
]

resource webapp 'Microsoft.Web/sites@2022-09-01' = {
  name: webAppName
  location: location
  kind: 'app,linux'
  properties: {
    serverFarmId: plan.id
    siteConfig: {
      linuxFxVersion: 'DOTNET|8.0'
      appSettings: enableAzureSql ? union(appSettingsBase, [
        {
          name: 'ConnectionStrings__DefaultConnection'
          value: 'Server=tcp:${sqlServerName}.database.windows.net,1433;Initial Catalog=${sqlDbName};Persist Security Info=False;User ID=${sqlAdminUser};Password=${sqlAdminPassword};MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;'
        }
      ]) : appSettingsBase
    }
    httpsOnly: true
  }
}

@description('Optional Azure SQL resources')
resource sqlServer 'Microsoft.Sql/servers@2022-05-01-preview' = if (enableAzureSql) {
  name: sqlServerName
  location: location
  properties: {
    administratorLogin: sqlAdminUser
    administratorLoginPassword: sqlAdminPassword
    publicNetworkAccess: 'Enabled'
  }
  tags: {}
}

resource sqlDb 'Microsoft.Sql/servers/databases@2022-05-01-preview' = if (enableAzureSql) {
  name: '${sqlServer.name}/${sqlDbName}'
  location: location
  sku: {
    name: 'Basic'
    tier: 'Basic'
  }
  properties: {}
}

output webAppUrl string = 'https://${webAppName}.azurewebsites.net'

