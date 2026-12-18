## Overview

This is a code base of main solution https://samstarter.com
Samstarter API is a main API of a software asset management system Samstarter.

## Introduction

Samstarter allows you to fulfill all basic requirements of software asset management process in your company. It brings altogether assets as users' machines, software and licenses.

## Local API and database

The API development profile uses Windows integrated authentication to connect to `localhost\MSSQLSERVER01`, database `SamStarter`. The EF model is in `SWI.SoftStock.ServerApps.DataModel2`; repository implementations are in `SWI.SoftStock.ServerApps.DataAccess2`.

Apply the initial schema from the solution folder:

```powershell
$env:_ProjectDataBuildActive = 'false'
$env:EnableProjectDataOnBuild = 'false'
dotnet ef database update --project src/SWI.SoftStock.ServerApps.DataModel2/SWI.SoftStock.ServerApps.DataModel2.csproj --startup-project src/SWI.SoftStock.WebApi.IIS2/SWI.SoftStock.WebApi.IIS2.csproj --context MainDbContext
```

Start the API with the local launch profile:

```powershell
dotnet run --project src/SWI.SoftStock.WebApi.IIS2/SWI.SoftStock.WebApi.IIS2.csproj --launch-profile SWI.SoftStock.WebApi.IIS2
```

The API listens at `http://localhost:8080`; Swagger is at `/swagger`. A fresh database is initialized by the single `InitialCreate` migration. It creates the EF/Identity schema, uploaded-document ownership columns, agent enrollment tables, the three read-only views, default license types, the `Free` account (100 machines), and the `Admin`, `Manager`, and `User` roles. Run the migration once before starting either API.

The development mail settings are placeholders. Configure a local SMTP service before expecting registration verification emails to be delivered.
