# Blazor App Scaffold — Filtec.Admin

Setup guide for the `Filtec.Admin` Blazor Server project.

---

## Create the Project

Run from `Filtec/` (sibling to existing projects):

```bash
# 1. Create Blazor Server project
dotnet new blazorserver -n Filtec.Admin -f net10.0 --no-https false

cd Filtec.Admin

# 2. Add to solution (from repo root)
dotnet sln ../Formula.Calculator.slnx add Filtec.Admin/Filtec.Admin.csproj
```

---

## Filtec.Admin.csproj

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <RootNamespace>Filtec.Admin</RootNamespace>
  </PropertyGroup>

  <ItemGroup>
    <!-- AntBlazor -->
    <PackageReference Include="AntDesign" Version="0.21.*" />

    <!-- Plan B export -->
    <PackageReference Include="ClosedXML" Version="0.104.*" />

    <!-- Logging -->
    <PackageReference Include="Microsoft.Extensions.Logging.Log4Net.AspNetCore" Version="8.0.0" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\Filtec.Models\Filtec.Models.csproj" />
    <ProjectReference Include="..\Filtec.Services.Interface\Filtec.Services.Interface.csproj" />
    <ProjectReference Include="..\Filtec.Services\Filtec.Services.csproj" />
    <ProjectReference Include="..\Filtec.Data.Sql\Filtec.Data.Sql.csproj" />
    <ProjectReference Include="..\Filtec.Data.Json\Filtec.Data.Json.csproj" />
  </ItemGroup>

</Project>
```

---

## Program.cs

```csharp
using Filtec.Admin.State;
using Filtec.Data.Sql.Dependency;
using Filtec.Data.Json.Dependency;
using Filtec.Services;

var builder = WebApplication.CreateBuilder(args);

// Blazor Server + AntBlazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddAntDesign();

// API controllers (export endpoints — Plan B)
builder.Services.AddControllers();

// Data source switching: "Sql" or "Json"
var dataSource = builder.Configuration["DataSource"];
if (dataSource == "Sql")
    builder.Services.RegistryHandlers(builder.Configuration);   // Filtec.Data.Sql
else
    builder.Services.RegistryHandlers(builder.Configuration);   // Filtec.Data.Json

// Services
builder.Services.RegistryServices();

// Scoped state services (per SignalR circuit = per browser tab)
builder.Services.AddScoped<MaterialsState>();
builder.Services.AddScoped<FormulasState>();
builder.Services.AddScoped<ProductsState>();
builder.Services.AddScoped<SuppliersState>();
builder.Services.AddScoped<SearchTagsState>();

// Unit types singleton (loaded once — never changes at runtime)
builder.Services.AddSingleton<UnitTypesCache>();

// Logging
builder.Logging.AddLog4Net("Log4Net/log4net.config");

var app = builder.Build();

if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Error");

app.UseStaticFiles();
app.UseRouting();
app.UseAntiforgery();
app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
```

---

## appsettings.json

```json
{
  "DataSource": "Sql",
  "SqlConfiguration": {
    "ConnectionString": "Server=.;Database=FiltecDB;Trusted_Connection=True;"
  },
  "NumberConfiguration": {
    "Revenue": 0.18,
    "Tax": 0.13
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

## appsettings.Development.json

```json
{
  "DataSource": "Json",
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Information"
    }
  }
}
```

---

## _Imports.razor

```razor
@using System.Net.Http
@using System.Net.Http.Json
@using Microsoft.AspNetCore.Components
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Routing
@using Microsoft.AspNetCore.Components.Web
@using Microsoft.AspNetCore.Components.Web.Virtualization
@using Microsoft.JSInterop
@using AntDesign
@using AntDesign.TableModels
@using Filtec.Admin
@using Filtec.Admin.Components.BaseTable
@using Filtec.Admin.Components.ListToolbar
@using Filtec.Admin.State
@using Filtec.Admin.Models
@using Filtec.Admin.Helpers
@using Filtec.Models
@using Filtec.Services.Interface
```

---

## App.razor

```razor
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Filtec — Formula Calculator</title>
    <base href="/" />
    <link rel="stylesheet" href="_content/AntDesign/css/ant-design-blazor.css" />
    <link rel="stylesheet" href="css/app.css" />
    <HeadOutlet />
</head>
<body>
    <Routes />
    <script src="_framework/blazor.server.js"></script>
    <script src="_content/AntDesign/js/ant-design-blazor.js"></script>
    <script src="js/export.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/xlsx/0.18.5/xlsx.full.min.js"></script>
    <AntContainer />
</body>
</html>
```

> `<AntContainer />` is required by AntBlazor for `IMessageService` and `INotificationService` to render overlays.

---

## wwwroot/css/app.css

```css
/* AntBlazor CSS variable theme overrides */
:root {
    --ant-primary-color:            #7B68EE;   /* MediumSlateBlue — WinForms match */
    --ant-primary-color-hover:      #6a57e0;
    --ant-primary-color-active:     #5a47d0;
    --ant-primary-1:                #f0eeff;   /* row hover background tint */
    --ant-primary-color-outline:    rgba(123, 104, 238, 0.2);

    --ant-font-family:              'Segoe UI', sans-serif;
    --ant-font-size-base:           14px;

    --ant-table-header-bg:          #e8e8e8;
    --ant-table-header-color:       #262626;
    --ant-table-header-sort-active-bg: #dcdcdc;
    --ant-table-header-sort-hover-bg:  #e0e0e0;

    --ant-border-radius-base:       6px;
    --ant-body-background:          #f8f9fa;
}

*, *::before, *::after {
    box-sizing: border-box;
}

body {
    margin: 0;
    background: var(--ant-body-background);
    font-family: var(--ant-font-family);
}

/* Table row hover */
.ant-table-tbody > tr:hover > td {
    background-color: var(--ant-primary-1) !important;
}
```

---

## wwwroot/js/export.js (Plan A — SheetJS)

```javascript
// Called from Blazor via IJSRuntime.InvokeVoidAsync("exportHelpers.downloadJson", data, filename)
window.exportHelpers = {
    downloadJson: function (jsonData, filename) {
        const data = JSON.parse(jsonData);
        const wb = XLSX.utils.book_new();
        const ws = XLSX.utils.json_to_sheet(data);
        XLSX.utils.book_append_sheet(wb, ws, "Sheet1");
        XLSX.writeFile(wb, filename + ".xlsx");
    },

    downloadBuffer: function (base64Buffer, filename) {
        const bytes = Uint8Array.from(atob(base64Buffer), c => c.charCodeAt(0));
        const blob = new Blob([bytes], {
            type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        });
        const url = URL.createObjectURL(blob);
        const a = document.createElement("a");
        a.href = url;
        a.download = filename + ".xlsx";
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        URL.revokeObjectURL(url);
    }
};
```

---

## Properties/launchSettings.json

```json
{
  "profiles": {
    "Filtec.Admin": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "applicationUrl": "https://localhost:5001;http://localhost:5000",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

---

## Folder Init Checklist

After scaffold, create these empty files/folders to match `doc/14-solution-structure.md`:

```
Filtec/Filtec.Admin/
├── State/
│   ├── MaterialsState.cs       (empty class, scoped)
│   ├── FormulasState.cs
│   ├── ProductsState.cs
│   ├── SuppliersState.cs
│   └── SearchTagsState.cs
├── Controllers/
│   └── ExportController.cs     (stub [ApiController])
├── Components/
│   ├── BaseTable/
│   │   ├── BaseTable.razor     (empty component)
│   │   ├── BaseTable.razor.css
│   │   └── BaseTableColumn.cs
│   ├── ListToolbar/
│   │   ├── ListToolbar.razor
│   │   └── ListToolbar.razor.css
│   ├── TagFilter/
│   │   └── TagFilter.razor
│   ├── UnitSelect/
│   │   └── UnitSelect.razor
│   ├── PriceDisplay/
│   │   └── PriceDisplay.razor
│   └── VolumeDiscountList/
│       └── VolumeDiscountList.razor
├── Pages/
│   ├── Materials/
│   │   ├── MaterialsList.razor     (@page "/materials")
│   │   └── MaterialForm.razor
│   ├── Products/
│   │   ├── ProductsList.razor      (@page "/products")
│   │   └── ProductForm.razor
│   ├── Formulas/
│   │   ├── FormulasList.razor      (@page "/formulas")
│   │   ├── FormulaForm.razor
│   │   └── FormulaItemsTable.razor
│   ├── Suppliers/
│   │   ├── SuppliersList.razor     (@page "/suppliers")
│   │   └── SupplierForm.razor
│   └── SearchTags/
│       ├── SearchTagsList.razor    (@page "/search-tags")
│       └── SearchTagForm.razor
├── Models/                         (view-model POCOs with data annotations)
│   ├── MaterialFormModel.cs
│   ├── FormulaFormModel.cs
│   ├── ProductFormModel.cs
│   ├── SupplierFormModel.cs
│   └── SearchTagFormModel.cs
├── Helpers/
│   └── FormatHelper.cs             (AsCRC, AsUSD, AsPercentage, AsDash, AsTime, FormatDays)
└── Log4Net/
    └── log4net.config
```

---

## Build & Run Verification

```bash
# Build entire solution
dotnet build Formula.Calculator.slnx

# Run Filtec.Admin
dotnet run --project Filtec/Filtec.Admin/Filtec.Admin.csproj

# App loads at:
# https://localhost:5001
# http://localhost:5000
```

Expected: App loads in browser, AntBlazor Tabs render with 5 tabs, primary color is #7B68EE.
