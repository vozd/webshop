# IIS Same Domain Setup (Front + CMS + API)

## Target URLs
- Front: https://example.com/
- CMS: https://example.com/cms
- API: https://example.com/api

## Publish Profiles
- API profile: src/WebshopCleanArchitecture.API/Properties/PublishProfiles/IIS-API.pubxml
- CMS profile: src/WebshopCleanArchitecture.CMS.Web/Properties/PublishProfiles/IIS-CMS.pubxml
- Front profile: src/WebshopCleanArchitecture.Front.Web/Properties/PublishProfiles/IIS-Front.pubxml

## Publish Commands
Run from solution root:

~~~powershell
dotnet publish src/WebshopCleanArchitecture.Front.Web/WebshopCleanArchitecture.Front.Web.csproj -c Release -p:PublishProfile=IIS-Front
dotnet publish src/WebshopCleanArchitecture.CMS.Web/WebshopCleanArchitecture.CMS.Web.csproj -c Release -p:PublishProfile=IIS-CMS
dotnet publish src/WebshopCleanArchitecture.API/WebshopCleanArchitecture.API.csproj -c Release -p:PublishProfile=IIS-API
~~~

## IIS Structure
1. Create site for Front and point physical path to publish/front.
2. Under same site create Application named cms and point to publish/cms.
3. Under same site create Application named api and point to publish/api.
4. Use dedicated app pool per app (recommended).

## Important Settings
- API and CMS read PathBase from configuration/environment:
  - API PathBase: /api
  - CMS PathBase: /cms
- Front runs at root (/).
- In production set ApiBaseUrl for Front and CMS to same domain API endpoint.

## SQL Server
Development appsettings enables SQL Server mode in API:

~~~json
"Database": {
  "UseInMemory": false
}
~~~

Create/update database from solution root:

~~~powershell
dotnet ef database update --project src/WebshopCleanArchitecture.Infrastructure/WebshopCleanArchitecture.Infrastructure.csproj --startup-project src/WebshopCleanArchitecture.API/WebshopCleanArchitecture.API.csproj
~~~

## Seed Password Secrets (No plaintext in appsettings)
Seed user passwords are now read from secret keys:
- `Auth:SeedPasswords:admin`
- `Auth:SeedPasswords:editor`
- `Auth:SeedPasswords:viewer`

Use environment variables with double underscore naming:
- `Auth__SeedPasswords__admin`
- `Auth__SeedPasswords__editor`
- `Auth__SeedPasswords__viewer`

### Local development (PowerShell session)
~~~powershell
$env:Auth__SeedPasswords__admin = "Admin123!"
$env:Auth__SeedPasswords__editor = "Editor123!"
$env:Auth__SeedPasswords__viewer = "Viewer123!"
~~~

### Persistent local machine variables
~~~powershell
setx Auth__SeedPasswords__admin "Admin123!"
setx Auth__SeedPasswords__editor "Editor123!"
setx Auth__SeedPasswords__viewer "Viewer123!"
~~~

### IIS Production
Add environment variables in API `web.config` under `aspNetCore/environmentVariables` or configure them in the app pool environment.

Important:
- If a seed password secret is missing, that user is skipped.
- Seeder creates users only if they do not exist.
