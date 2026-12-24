<div align="center">

<!-- Animated Gradient Wave Header -->
<img width="100%" src="https://capsule-render.vercel.app/api?type=waving&height=225&color=0:0f172a,48:6d28d9,100:10b981&text=CLIENT__CITY__PROGECT&fontColor=ffffff&fontSize=46&fontAlignY=37&desc=.NET%208%20%E2%80%A2%20ASP.NET%20Core%20Web%20API%20%E2%80%A2%20Blazor%20Web%20App%20%E2%80%A2%20Dapper%20%E2%80%A2%20LocalDB&descAlignY=60&descSize=16&animation=fadeIn" alt="CLIENT_CITY_PROGECT Banner" />

<!-- Animated Typing Subtitle -->
<img src="https://readme-typing-svg.demolab.com?font=Fira+Code&weight=600&size=19&duration=2800&pause=900&color=34D399&center=true&vCenter=true&width=780&lines=4-Layer+.NET+8+Client+%26+City+Management+Platform;Relational+SQL+Server+LocalDB+%2B+Dapper+Multi-Mapping;Full+CRUD+REST+API+%2B+Interactive+Blazor+Web+App;Custom+Data+Annotations+%2B+Live+Age+%26+Name+Filtering" alt="Typing animation" />

<br />

<!-- Primary Tech Stack Badges -->
<img src="https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 8.0" />
<img src="https://img.shields.io/badge/C%23-N--Tier_App-239120?style=for-the-badge" alt="C#" />
<img src="https://img.shields.io/badge/ASP.NET_Core-Web_API-0284C7?style=for-the-badge&logo=dotnet&logoColor=white" alt="ASP.NET Core Web API" />
<img src="https://img.shields.io/badge/Blazor-Interactive_Server-6D28D9?style=for-the-badge&logo=blazor&logoColor=white" alt="Blazor Web App" />
<img src="https://img.shields.io/badge/Dapper-2.1.35-059669?style=for-the-badge" alt="Dapper ORM" />
<img src="https://img.shields.io/badge/SQL_Server-LocalDB-CC2927?style=for-the-badge" alt="SQL Server LocalDB" />
<img src="https://img.shields.io/badge/Swagger-OpenAPI-85EA2D?style=for-the-badge&logo=swagger&logoColor=111827" alt="Swagger OpenAPI" />

<br />

<!-- Compact Project Meta Pills -->
<img src="https://img.shields.io/badge/Solution-4_Projects-6366F1?style=flat-square" alt="4 Projects" />
<img src="https://img.shields.io/badge/DB_Tables-2_(1--to--Many)-10B981?style=flat-square" alt="2 Relational Tables" />
<img src="https://img.shields.io/badge/API_Routes-8_Active_%2B_3_Legacy-F59E0B?style=flat-square" alt="API Routes" />
<img src="https://img.shields.io/badge/IDE-Visual_Studio_2022-8B5CF6?style=flat-square" alt="Visual Studio 2022" />
<a href="https://github.com/Emanuelbinyamin"><img src="https://img.shields.io/badge/Author-Emanuelbinyamin-0F172A?style=flat-square&logo=github&logoColor=white" alt="GitHub Author" /></a>

<br /><br />

<!-- Quick Navigation Bar -->
<a href="#overview"><img src="https://img.shields.io/badge/✨_Overview-0F172A?style=flat-square" alt="Overview" /></a>
<a href="#architecture"><img src="https://img.shields.io/badge/🏗️_Architecture-6D28D9?style=flat-square" alt="Architecture" /></a>
<a href="#file-system"><img src="https://img.shields.io/badge/🗂️_File_System-4F46E5?style=flat-square" alt="File System" /></a>
<a href="#database"><img src="https://img.shields.io/badge/🗄️_Database-059669?style=flat-square" alt="Database" /></a>
<a href="#api-reference"><img src="https://img.shields.io/badge/📡_API_Reference-0284C7?style=flat-square" alt="API Reference" /></a>
<a href="#validation"><img src="https://img.shields.io/badge/🛡️_Validation-D97706?style=flat-square" alt="Validation" /></a>
<a href="#ui-features"><img src="https://img.shields.io/badge/🎨_UI_&_Theme-DB2777?style=flat-square" alt="UI Features" /></a>
<a href="#quick-start"><img src="https://img.shields.io/badge/🚀_Quick_Start-10B981?style=flat-square" alt="Quick Start" /></a>
<a href="#notes"><img src="https://img.shields.io/badge/🛠️_Known_Notes-DC2626?style=flat-square" alt="Known Notes" /></a>

</div>

---

<a id="overview"></a>
## ✨ Overview

**`CLIENT_CITY_PROGECT`** is a **4-layer full-stack .NET 8 application** for managing **Clients** and **Cities** backed by a relational **SQL Server LocalDB** database via **Dapper**. Unlike an in-memory demo, it splits responsibilities cleanly into four projects inside one solution: shared validated domain models, a parameterized SQL Data Access Layer (DAL), an ASP.NET Core REST API with Swagger UI, and a **.NET 8 Blazor Web App** (`InteractiveServer`) with full CRUD modals, live filtering, password visibility toggle, and relational delete protection.

<table>
  <tr>
    <td width="25%" valign="top" align="center">
      <h3>🧩 Model</h3>
      <img src="https://img.shields.io/badge/clients.model-net8.0-7C3AED?style=flat-square" alt="Model Layer" />
      <p align="left">
        Defines <code>Client</code>, <code>City</code>, DataAnnotations regex rules, computed <code>Age</code>, and custom <code>ValidBirthYearAttribute</code>.
      </p>
    </td>
    <td width="25%" valign="top" align="center">
      <h3>🗄️ Data (DAL)</h3>
      <img src="https://img.shields.io/badge/Clients.Data-Dapper_2.1.35-059669?style=flat-square" alt="Data Layer" />
      <p align="left">
        Static DAL helpers (<code>_Dal</code>, <code>Client_Dal</code>, <code>City_Dal</code>) executing parameterized SQL and <code>INNER JOIN</code> multi-mapping against LocalDB.
      </p>
    </td>
    <td width="25%" valign="top" align="center">
      <h3>⚡ Web API</h3>
      <img src="https://img.shields.io/badge/Clients.API-Swagger_6.4.0-0284C7?style=flat-square" alt="API Layer" />
      <p align="left">
        Exposes RESTful CRUD endpoints under <code>/api/Clients</code> and <code>/api/City</code> with interactive OpenAPI docs at <code>/swagger</code>.
      </p>
    </td>
    <td width="25%" valign="top" align="center">
      <h3>🖥️ Blazor UI</h3>
      <img src="https://img.shields.io/badge/Clients.Blazor-InteractiveServer-DB2777?style=flat-square" alt="Blazor Layer" />
      <p align="left">
        Single-page dashboard consuming both APIs via <code>ClientService</code> &amp; <code>CityService</code> with live search, age bounds, and modal dialogs.
      </p>
    </td>
  </tr>
</table>

> [!NOTE]
> The local database binaries (`Clients.Data/Db_Clients.mdf` and `Db_Clients_log.ldf`, 8 MB each) are **excluded via `.gitignore`**. To run the project locally, install SQL Server Express LocalDB and recreate the two tables using the reconstructed script in the [Database section](#database).

---

<a id="architecture"></a>
## 🏗️ Architecture & Interactive Flows

### 1. Color-Coded 4-Layer N-Tier Architecture

```mermaid
flowchart TB
    subgraph Browser ["🌐 Web Browser"]
        USER["👤 End User<br/>Desktop / Mobile Browser"]
    end

    subgraph Presentation ["🖥️ Clients.Blazor  •  https://localhost:7143  (http: 5125)"]
        PAGE["📄 Components/Pages/TheMainPage.razor<br/>InteractiveServer • Client &amp; City CRUD<br/>Live Filter • Confirmation Dialogs"]
        STYLES["🎨 wwwroot/MainPageCSS/<br/>City.css • Client.css • Filter.css"]
        CSVC["🔌 Services/ClientService.cs<br/>Singleton • /api/Clients"]
        CTSVC["🔌 Services/CityService.cs<br/>Singleton • /api/City"]
    end

    subgraph API ["⚡ Clients.API  •  https://localhost:7160  (http: 5267)"]
        SWAG["📘 Swagger / OpenAPI<br/>/swagger (Development)"]
        CLCTRL["🧭 ClientsController.cs<br/>Route: api/Clients"]
        CTCTRL["🧭 CityController.cs<br/>Route: api/City"]
    end

    subgraph DAL ["🗄️ Clients.Data  •  Dapper 2.1.35 + SqlClient 4.8.6"]
        CLDAL["📦 Client_Dal.cs<br/>INNER JOIN + Multi-Mapping"]
        CTDAL["📦 City_Dal.cs<br/>Table_City CRUD"]
        BASE["⚙️ _Dal.cs<br/>LocalDB Connection &amp; Query/Execute"]
        DB[("💾 SQL Server LocalDB<br/>Db_Clients.mdf<br/>Table_City &amp; Table_Client")]
    end

    subgraph Model ["🧩 clients.model  •  Shared Class Library"]
        ENT["📐 Client.cs • City.cs<br/>ValidBirthYearAttribute.cs"]
    end

    USER <-->|"SignalR / DOM"| PAGE
    STYLES -.->|"Styles"| PAGE
    PAGE <-->|"DI @inject"| CSVC
    PAGE <-->|"DI @inject"| CTSVC
    CSVC <-->|"HTTPS JSON"| CLCTRL
    CTSVC <-->|"HTTPS JSON"| CTCTRL
    SWAG -.->|"Tests"| CLCTRL
    SWAG -.->|"Tests"| CTCTRL
    CLCTRL <--> CLDAL
    CTCTRL <--> CTDAL
    CLDAL --> BASE
    CTDAL --> BASE
    BASE <-->|"T-SQL"| DB
    ENT -.->|"ProjectRef"| Presentation
    ENT -.->|"ProjectRef"| API
    ENT -.->|"ProjectRef"| DAL

    classDef userStyle fill:#0c4a6e,stroke:#38bdf8,stroke-width:2px,color:#f8fafc
    classDef uiStyle fill:#4a044e,stroke:#e879f9,stroke-width:2px,color:#f8fafc
    classDef svcStyle fill:#1e1b4b,stroke:#818cf8,stroke-width:2px,color:#f8fafc
    classDef apiStyle fill:#172554,stroke:#60a5fa,stroke-width:2px,color:#f8fafc
    classDef dalStyle fill:#064e3b,stroke:#34d399,stroke-width:2px,color:#f8fafc
    classDef dbStyle fill:#451a03,stroke:#fbbf24,stroke-width:2px,color:#f8fafc
    classDef modelStyle fill:#500724,stroke:#f472b6,stroke-width:2px,color:#f8fafc

    class USER userStyle
    class PAGE,STYLES uiStyle
    class CSVC,CTSVC svcStyle
    class SWAG,CLCTRL,CTCTRL apiStyle
    class CLDAL,CTDAL,BASE dalStyle
    class DB dbStyle
    class ENT modelStyle
```

### 2. End-to-End CRUD & Relational Delete Guard Flow

```mermaid
sequenceDiagram
    autonumber
    actor U as 👤 User
    participant UI as 📄 TheMainPage.razor
    participant S as 🔌 Client / City Service
    participant API as 🧭 Web API Controllers
    participant DAL as ⚙️ Dapper DAL (_Dal)
    participant DB as 💾 LocalDB (mdf)

    rect rgba(59, 130, 246, 0.14)
        Note over U,DB: 🟢 Initial Page Load
        UI->>S: SetDefaults() → ClientService.Read() & CityService.Read()
        S->>API: GET /api/Clients & GET /api/City
        API->>DAL: Client_Dal.GetAll() & City_Dal.GetAll()
        DAL->>DB: INNER JOIN Table_Client + Table_City
        DB-->>DAL: Relational rows
        DAL-->>UI: Mapped List&lt;Client&gt; + List&lt;City&gt;
    end

    rect rgba(16, 185, 129, 0.14)
        Note over U,DB: 🟡 Create / Update Client
        U->>UI: Fill EditForm + choose City + Submit
        UI->>UI: DataAnnotations + City required check
        UI->>S: Create(editClient) or Update(editClient)
        S->>API: POST /api/Clients or PUT /api/Clients/{id}
        API->>DAL: Title-case names, build FullName, save CityId FK
        DAL->>DB: Parameterized INSERT / UPDATE
        UI->>S: LoadClients() refresh & reset form
    end

    rect rgba(239, 68, 68, 0.14)
        Note over U,DB: 🛡️ Safe City Delete Guard
        U->>UI: Select city → open modal → click 🗑️
        UI->>UI: Check IsCityInUse (clients.Any(c =&gt; c.City.Id == id))
        alt City is linked to a client
            UI-->>U: Modal alert "Cannot delete (the city is related to a client)"
        else City has no clients
            UI-->>U: Confirm "Are You Sure?" → Yes
            UI->>S: CityService.Delete(selectedCityId)
            S->>API: DELETE /api/City/{id}
            API->>DAL: DELETE FROM Table_City WHERE Id = @Id
        end
    end
```

### 3. `TheMainPage.razor` UI State Machine

```mermaid
stateDiagram-v2
    [*] --> Loading : OnInitializedAsync()
    Loading --> Dashboard : Clients &amp; Cities loaded

    state Dashboard : 📋 Main Dashboard (Create Client + Cards)
    state EditClient : ✏️ Edit Client Mode (#GoToEditSection)
    state DeleteClient : ⚠️ Inline Delete Card Confirm
    state CityModal : 🏙️ City Add / Edit / Delete Modal
    state FeedbackModal : 🔔 Blurred Page Message Backdrop

    Dashboard --> EditClient : Click ✏️ on card
    EditClient --> FeedbackModal : Submit Update
    EditClient --> Dashboard : Click Cancel

    Dashboard --> DeleteClient : Click ❌ on card
    DeleteClient --> FeedbackModal : Click ✔ Yes
    DeleteClient --> Dashboard : Click X No

    Dashboard --> CityModal : Click + (top-left)
    CityModal --> FeedbackModal : Save / Delete / Blocked
    CityModal --> Dashboard : Click - (close)

    FeedbackModal --> Dashboard : Click Close

    classDef load fill:#1e293b,stroke:#94a3b8,color:#f8fafc
    classDef main fill:#172554,stroke:#60a5fa,color:#f8fafc
    classDef edit fill:#3b0764,stroke:#c084fc,color:#f8fafc
    classDef del  fill:#450a0a,stroke:#f87171,color:#f8fafc
    classDef city fill:#064e3b,stroke:#34d399,color:#f8fafc
    classDef msg  fill:#451a03,stroke:#fbbf24,color:#f8fafc

    class Loading load
    class Dashboard main
    class EditClient edit
    class DeleteClient del
    class CityModal city
    class FeedbackModal msg
```

---

<a id="file-system"></a>
## 🗂️ Repository File System

> [!TIP]
> The solution file **`WebApp_Clients.sln`** sits inside **`clients.model/`** rather than the repository root. Pay attention to the lowercase folder and `.csproj` name (`clients.model/clients.model.csproj`) when building outside Visual Studio on Linux/macOS.

```text
CLIENT_CITY_PROGECT/                               # Repository root (43 tracked files incl. README)
├── .gitignore                                     # Excludes .vs/, bin/, obj/, *.user, *.suo, *.mdf, *.ldf
├── README.md                                      # This documentation
│
├── 🧩 clients.model/                              # Shared domain models & validation (net8.0)
│   ├── WebApp_Clients.sln                         # ⭐ Visual Studio Solution (links all 4 projects)
│   ├── clients.model.csproj                       # Class library project file
│   ├── City.cs                                    # City entity (Id, Name) + DataAnnotations
│   ├── Client.cs                                  # Client entity, regex rules, Age, City nav property
│   └── ValidBirthYearAttribute.cs                 # Custom ValidationAttribute (0 ≤ Age ≤ 120)
│
├── 🗄️ Clients.Data/                               # Data Access Layer — Dapper + SqlClient (net8.0)
│   ├── Clients.Data.csproj                        # Dapper 2.1.35 & System.Data.SqlClient 4.8.6
│   ├── _Dal.cs                                    # LocalDB connection string + QuerySql/ExecuteSql helpers
│   ├── City_Dal.cs                                # Table_City SQL CRUD
│   └── Client_Dal.cs                              # Table_Client SQL CRUD + INNER JOIN multi-mapping
│   # (Db_Clients.mdf & Db_Clients_log.ldf excluded via .gitignore — 16 MB combined)
│
├── ⚡ Clients.API/                                # ASP.NET Core Web API (net8.0)
│   ├── Clients.API.csproj                         # Swashbuckle.AspNetCore 6.4.0 + refs Data & Model
│   ├── Program.cs                                 # Controllers, Swagger UI (Dev), HTTPS, Routing
│   ├── Clients.API.http                           # Template HTTP test file (still /weatherforecast/)
│   ├── appsettings.json                           # Base logging & AllowedHosts
│   ├── appsettings.Development.json               # Development log overrides
│   ├── Properties/
│   │   └── launchSettings.json                    # Ports: https://localhost:7160 | http://localhost:5267
│   └── Controllers/
│       ├── CityController.cs                      # /api/City (GET, POST, PUT, DELETE)
│       └── ClientsController.cs                   # /api/Clients (4 DB CRUD + 3 legacy static routes)
│
└── 🖥️ Clients.Blazor/                             # .NET 8 Blazor Web App — InteractiveServer
    ├── Clients.Blazor.csproj                      # Web app referencing Clients.Model
    ├── Program.cs                                 # InteractiveServer, Antiforgery, HttpClient, Singletons
    ├── appsettings.json                           # Base logging & AllowedHosts
    ├── appsettings.Development.json               # Development log overrides
    ├── Properties/
    │   └── launchSettings.json                    # Ports: https://localhost:7143 | http://localhost:5125
    ├── Services/
    │   ├── CityService.cs                         # HttpClient → https://localhost:7160/api/City
    │   └── ClientService.cs                       # HttpClient → https://localhost:7160/api/Clients
    ├── Components/
    │   ├── _Imports.razor                         # Shared Razor @using directives
    │   ├── App.razor                              # Root HTML document + blazor.web.js
    │   ├── Routes.razor                           # Component router
    │   ├── Layout/
    │   │   ├── MainLayout.razor (+ .css)          # Default minimal layout shell
    │   │   └── OtherLayout.razor (+ .css)         # Active layout used by TheMainPage.razor
    │   └── Pages/
    │       ├── Error.razor                        # /Error diagnostic page
    │       └── TheMainPage.razor                  # ⭐ Main UI: City modal, Client form, Filter & Cards
    └── wwwroot/
        ├── app.css                                # Global Bootstrap / validation helpers
        ├── favicon.png                            # App icon
        ├── MainPaige.css                          # Unused legacy stylesheet draft (typo in filename)
        ├── bootstrap/
        │   ├── bootstrap.min.css                  # Bundled Bootstrap CSS
        │   └── bootstrap.min.css.map              # Source map
        └── MainPageCSS/
            ├── City.css                           # Top-left city modal, blurred backdrop & alerts
            ├── Client.css                         # Card grid, form inputs, password toggle, delete UI
            └── Filter.css                         # Floating filter drawer, hide/show buttons & counts
```

<details>
<summary><b>📋 Click to expand: Key File Responsibility Matrix</b></summary>

| Layer | File | Core Responsibility |
| :--- | :--- | :--- |
| ![Model](https://img.shields.io/badge/Model-7C3AED?style=flat-square) | `clients.model/Client.cs` | Properties, regex DataAnnotations, computed `Age`, `City` reference, name title-casing ctor. |
| ![Model](https://img.shields.io/badge/Model-7C3AED?style=flat-square) | `clients.model/ValidBirthYearAttribute.cs` | Enforces integer birth year yielding age between `0` and `120`. |
| ![Data](https://img.shields.io/badge/DAL-059669?style=flat-square) | `Clients.Data/_Dal.cs` | Builds `(LocalDB)\MSSQLLocalDB` connection string; provides `QuerySql<T>` (single + multi-map) & `ExecuteSql`. |
| ![Data](https://img.shields.io/badge/DAL-059669?style=flat-square) | `Clients.Data/Client_Dal.cs` | `INNER JOIN` query populating `client.City`, plus parameterized `Insert`, `Update`, `Delete`. |
| ![Data](https://img.shields.io/badge/DAL-059669?style=flat-square) | `Clients.Data/City_Dal.cs` | Parameterized CRUD queries against `Table_City`. |
| ![API](https://img.shields.io/badge/API-0284C7?style=flat-square) | `Clients.API/Controllers/ClientsController.cs` | Bridges REST routes under `/api/Clients` to `Client_Dal` (plus 3 unused legacy routes). |
| ![API](https://img.shields.io/badge/API-0284C7?style=flat-square) | `Clients.API/Controllers/CityController.cs` | Bridges REST routes under `/api/City` to `City_Dal`. |
| ![Service](https://img.shields.io/badge/Service-4F46E5?style=flat-square) | `Clients.Blazor/Services/ClientService.cs` & `CityService.cs` | Typed JSON wrappers calling `https://localhost:7160/api/...` with camelCase deserialization. |
| ![UI](https://img.shields.io/badge/UI-DB2777?style=flat-square) | `Clients.Blazor/Components/Pages/TheMainPage.razor` | Full single-page app: City CRUD modal, Client `EditForm`, live Filter sidebar, pastel card list & delete confirmations. |

</details>

---

<a id="database"></a>
## 🗄️ Database Schema & Dapper Multi-Mapping

### Entity-Relationship Diagram (Reconstructed from DAL SQL)

```mermaid
erDiagram
    TABLE_CITY ||--o{ TABLE_CLIENT : "assigned to"

    TABLE_CITY {
        int Id PK "IDENTITY"
        nvarchar Name "2-20 English letters"
    }

    TABLE_CLIENT {
        int Id PK "IDENTITY"
        nvarchar FirstName "2-15 English letters"
        nvarchar LastName "2-15 English letters"
        int BirthYear "4-digit, age 0-120"
        nvarchar Email "Max 30 chars"
        nvarchar Password "Plaintext (demo), 8-18 chars"
        nvarchar FullName "FirstName + LastName"
        int City FK "References TABLE_CITY.Id"
    }
```

### How Dapper Hydrates Nested `Client.City` Objects

`Client_Dal.GetAll()` joins `Table_Client` with `Table_City` and uses Dapper's multi-mapping overload (`splitOn: "Id"`) to split each SQL row at `Table_City.Id` and assign `client.City = city`:

```sql
SELECT
    Table_Client.Id, Table_Client.FirstName, Table_Client.LastName,
    Table_Client.BirthYear, Table_Client.Email, Table_Client.Password,
    Table_Client.FullName,
    Table_City.Id, Table_City.Name
FROM Table_Client
INNER JOIN Table_City ON Table_Client.City = Table_City.Id
```

<details>
<summary><b>🧱 Click to expand: Reconstructed <code>schema.sql</code> (Create LocalDB Tables)</b></summary>

> No `.sql` file is tracked in the repository because `Db_Clients.mdf` / `.ldf` were excluded by `.gitignore`. The script below is **reconstructed strictly from the column names and validation constraints** in `City_Dal.cs`, `Client_Dal.cs`, `City.cs`, and `Client.cs`:

```sql
CREATE TABLE Table_City (
    Id   INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(20) NOT NULL
);

CREATE TABLE Table_Client (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(15) NOT NULL,
    LastName  NVARCHAR(15) NOT NULL,
    BirthYear INT          NOT NULL,
    Email     NVARCHAR(30) NOT NULL,
    Password  NVARCHAR(18) NOT NULL,
    FullName  NVARCHAR(50) NOT NULL,
    City      INT          NOT NULL FOREIGN KEY REFERENCES Table_City(Id)
);

-- Optional sample seed data
INSERT INTO Table_City (Name) VALUES ('Haifa'), ('Holon'), ('Jerusalem');
```

Save the database file as **`Clients.Data/Db_Clients.mdf`** on SQL Server Express LocalDB (`(LocalDB)\MSSQLLocalDB`).

</details>

---

<a id="api-reference"></a>
## 📡 REST API Reference

Base URL: **`https://localhost:7160`** (Swagger UI: **`https://localhost:7160/swagger`**)

### City Endpoints (`/api/City`)

| Method | Route | Body | Action | Blazor Service |
| :---: | :--- | :--- | :--- | :---: |
| ![GET](https://img.shields.io/badge/GET-10B981?style=flat-square) | `/api/City` | — | `City_Dal.GetAll()` — returns all cities. | ✅ `Read()` |
| ![POST](https://img.shields.io/badge/POST-F59E0B?style=flat-square) | `/api/City` | `City` JSON | `City_Dal.Insert(curCity)` — inserts `Name`. | ✅ `Create(curCity)` |
| ![PUT](https://img.shields.io/badge/PUT-3B82F6?style=flat-square) | `/api/City/{id}` | `City` JSON | `City_Dal.Update(id, curCity)` — updates `Name`. | ✅ `Update(curCity)` |
| ![DELETE](https://img.shields.io/badge/DELETE-EF4444?style=flat-square) | `/api/City/{id}` | — | `City_Dal.Delete(id)` — deletes city by `Id`. | ✅ `Delete(id)` |

### Client Endpoints (`/api/Clients`)

| Method | Route | Body | Action | Status |
| :---: | :--- | :--- | :--- | :---: |
| ![GET](https://img.shields.io/badge/GET-10B981?style=flat-square) | `/api/Clients` | — | `Client_Dal.GetAll()` (`INNER JOIN` with `Table_City`). | ✅ Active (`Read()`) |
| ![POST](https://img.shields.io/badge/POST-F59E0B?style=flat-square) | `/api/Clients` | `Client` JSON | `Client_Dal.Insert(curClient)` — normalizes name casing & saves `City.Id`. | ✅ Active (`Create()`) |
| ![PUT](https://img.shields.io/badge/PUT-3B82F6?style=flat-square) | `/api/Clients/{id}` | `Client` JSON | `Client_Dal.Update(id, curClient)` — updates row *(uses `curClient.Id`)*. | ✅ Active (`Update()`) |
| ![DELETE](https://img.shields.io/badge/DELETE-EF4444?style=flat-square) | `/api/Clients/{id}` | — | `Client_Dal.Delete(id)` — deletes client by `Id`. | ✅ Active (`Delete()`) |
| ![PUT](https://img.shields.io/badge/PUT-64748B?style=flat-square) | `/api/Clients/SetCompleted/{id}` | `bool` | Mutates unused static `clients` list. | ⚠️ Legacy leftover |
| ![PUT](https://img.shields.io/badge/PUT-64748B?style=flat-square) | `/api/Clients/MoveUp/{id}` | — | Swaps inside unused static `clients` list. | ⚠️ Legacy leftover |
| ![PUT](https://img.shields.io/badge/PUT-64748B?style=flat-square) | `/api/Clients/MoveDown/{id}` | — | Swaps inside unused static `clients` list. | ⚠️ Legacy leftover |

<details>
<summary><b>🧪 Click to expand: Sample <code>curl</code> Request & JSON Payloads</b></summary>

```bash
# 🟢 Fetch all cities
curl -k https://localhost:7160/api/City

# 🟡 Create a city (English letters only, 2-20 chars)
curl -k -X POST https://localhost:7160/api/City \
  -H "Content-Type: application/json" \
  -d '{ "name": "Haifa" }'

# 🟡 Create a client linked to city Id = 1
curl -k -X POST https://localhost:7160/api/Clients \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "alex",
    "lastName": "levi",
    "birthYear": 2002,
    "email": "alex@example.com",
    "password": "Password1!",
    "fullName": "Alex Levi",
    "city": { "id": 1, "name": "Haifa" }
  }'
```

*(Backend `Client_Dal.Insert` title-cases `FirstName` → `"Alex"` and `LastName` → `"Levi"` before storing.)*

</details>

---

<a id="validation"></a>
## 🛡️ Model Validation Rules

All constraints are enforced via `System.ComponentModel.DataAnnotations` in `clients.model`:

| Entity | Property | Constraints | Pattern / Rule |
| :---: | :--- | :--- | :--- |
| ![City](https://img.shields.io/badge/City-059669?style=flat-square) | `Name` | Required • `2–20` chars | `^[a-zA-Z]+$` *(English letters only — no spaces)* |
| ![Client](https://img.shields.io/badge/Client-7C3AED?style=flat-square) | `FirstName` | Required • `2–15` chars | `^[a-zA-Z]+$` *(auto title-cased on save)* |
| ![Client](https://img.shields.io/badge/Client-7C3AED?style=flat-square) | `LastName` | Required • `2–15` chars | `^[a-zA-Z]+$` *(auto title-cased on save)* |
| ![Client](https://img.shields.io/badge/Client-7C3AED?style=flat-square) | `Email` | Required • Max `30` chars | `^[^@\s]+@[^@\s]+\.[^@\s]+$` |
| ![Client](https://img.shields.io/badge/Client-7C3AED?style=flat-square) | `Password` | Required • `8–18` chars | Uppercase + lowercase + digit + special char (`[\W_]`) |
| ![Client](https://img.shields.io/badge/Client-7C3AED?style=flat-square) | `BirthYear` | Required • `1000–9999` + `[ValidBirthYear]` | Custom attribute: `0 ≤ DateTime.Now.Year - BirthYear ≤ 120` |
| ![Client](https://img.shields.io/badge/Client-7C3AED?style=flat-square) | `City` | UI check in `TheMainPage.razor` | `selectedCityId >= 1` (`"City is required"`) |

---

<a id="ui-features"></a>
## 🎨 UI Features & Visual Theme

| Feature | How It Works |
| :--- | :--- |
| 🏙️ **City CRUD Modal (`+` / `-`)** | Floating top-left panel lets you create a new city, edit the currently selected city from the dropdown, or delete an unused city (blocked if any client references it). |
| 🧾 **Client Form & Password Toggle** | Centered `EditForm` with live validation summary, city dropdown (`ID: X, Name: Y`), `👁️` / `🙈` password visibility toggle, and smooth anchor jump (`#GoToEditSection`) on edit. |
| 🔍 **Collapsible Filter Drawer** | Fixed top-right panel filters clients by `FullName` prefix (case-insensitive, spaces stripped) and bounded `Min` / `Max` age (`0–120`), shows live client/city counts, lists cities 3-per-row, and toggles with **Hide / Show Filter**. |
| 🃏 **Pastel 2-Column Client Grid** | Alternating cards display `ID`, `First Name`, `Last Name`, `Email`, `Password`, `Birth Year`, computed `Age`, and `City`, with inline `⚠️ Are you sure? ⚠️` confirmation before deleting. |
| 🔔 **Blurred Feedback Modal** | Semi-transparent full-screen backdrop (`backdrop-filter: blur(5px)`) confirms every add, update, delete, or blocked action. |

**App CSS Color Palette (from `City.css`, `Client.css` & `Filter.css`):**

<p align="left">
  <img src="https://img.shields.io/badge/Page_BG-%23F2F9FE-F2F9FE?style=flat-square" alt="Page BG" />
  <img src="https://img.shields.io/badge/Odd_Card-%23F6F2D7-F6F2D7?style=flat-square" alt="Odd Card" />
  <img src="https://img.shields.io/badge/Even_Card-%23FCE0FF-FCE0FF?style=flat-square" alt="Even Card" />
  <img src="https://img.shields.io/badge/City_Modal-%23DAE9C7-DAE9C7?style=flat-square" alt="City Modal" />
  <img src="https://img.shields.io/badge/Filter_Panel-%23C2EAFB-C2EAFB?style=flat-square" alt="Filter Panel" />
  <img src="https://img.shields.io/badge/Primary_Btn-%23007BFF-007BFF?style=flat-square" alt="Primary Button" />
  <img src="https://img.shields.io/badge/Alert_Green-%23388E3C-388E3C?style=flat-square" alt="Alert Green" />
  <img src="https://img.shields.io/badge/Delete_Red-%23F44336-F44336?style=flat-square" alt="Delete Red" />
</p>

---

<a id="quick-start"></a>
## 🚀 Quick Start

### Prerequisites
- **Windows** *(required for `(LocalDB)\MSSQLLocalDB` without switching DB providers)*
- **.NET 8.0 SDK** (`net8.0` target across all 4 projects)
- **SQL Server Express LocalDB** with `Clients.Data/Db_Clients.mdf` created from the [reconstructed schema](#database)
- **Visual Studio 2022** *(recommended)* and trusted dev cert: `dotnet dev-certs https --trust`

> [!IMPORTANT]
> Two startup details are critical because of hardcoded paths and URLs:
> 1. **`_Dal.GetConnectionString()`** resolves `Directory.GetParent(Environment.CurrentDirectory)\Clients.Data\Db_Clients.mdf` — launch **`Clients.API`** with **`Clients.API/` as the working directory** (not the repo root).
> 2. **`CityService` & `ClientService`** call **`https://localhost:7160/api/...`** — start **`Clients.API`** with the **`https`** profile before opening Blazor.

### Option A — Visual Studio 2022
1. Open **`clients.model/WebApp_Clients.sln`**.
2. Right-click the solution → **Configure Startup Projects...** → **Multiple startup projects**.
3. Set **`Clients.API`** and **`Clients.Blazor`** to **Start** using their **`https`** profiles.
4. Press <kbd>F5</kbd> (or <kbd>Ctrl</kbd>+<kbd>F5</kbd>).

### Option B — Command Line (2 Terminals)

```bash
# 1️⃣ Clone the repository
git clone [https://github.com/Emanuelbinyamin/CLIENT_CITY_PROGECT.git](https://github.com/Emanuelbinyamin/CLIENT_CITY_PROGECT.git)
cd CLIENT_CITY_PROGECT

# 2️⃣ Terminal 1 — Start the API FROM inside Clients.API/ so LocalDB relative path resolves
cd Clients.API
dotnet run --launch-profile https

# 3️⃣ Terminal 2 — Start the Blazor Web App
cd ../Clients.Blazor
dotnet run --launch-profile https
```

### Local Service Endpoints

| Service | HTTPS URL | HTTP URL | IIS Express | Extra |
| :--- | :--- | :--- | :--- | :--- |
| ⚡ **Clients.API** | `https://localhost:7160` | `http://localhost:5267` | `http://localhost:35401` (SSL `44300`) | Swagger: `/swagger` |
| 🖥️ **Clients.Blazor** | `https://localhost:7143` | `http://localhost:5125` | `http://localhost:29943` (SSL `44393`) | Main app: `/` |

---

<a id="notes"></a>
## 🛠️ Known Limitations & Cleanup Checklist

> [!WARNING]
> This is an **educational / portfolio project** preserved in its original form. Never deploy it with real user credentials without replacing plaintext password handling first.

| Area | Severity | Details |
| :--- | :---: | :--- |
| **Plaintext Passwords** | 🔴 Security | `Client_Dal.cs` stores/reads raw passwords with no hashing, and `TheMainPage.razor` displays `<p><b>Password:</b> @curClient.Password</p>` directly on every card. |
| **Linux / macOS Paths & Casing** | 🔴 Build | Folder is `clients.model/clients.model.csproj`, while `Clients.API.csproj` & `Clients.Blazor.csproj` reference `..\Clients.Model\Clients.Model.csproj` and `Clients.Data.csproj` references `..\clients.model\Clients.Model.csproj`. `TheMainPage.razor` also uses lowercase `mainpagecss/*.css` instead of `MainPageCSS/*.css`, and `_Dal.cs` uses Windows `\` separators + LocalDB. |
| **Missing DB Binary in Git** | 🟡 Setup | `Db_Clients.mdf` / `.ldf` are excluded via `.gitignore` and no `.sql` migration file is included yet. |
| **DAL Connection Handling** | 🟠 Stability | `QuerySql<T>(sql, parameters)` and `ExecuteSql` omit `using` around `SqlConnection` (only the multi-mapping overload uses `await using`), and exceptions are swallowed with `Console.WriteLine` (`QuerySql` returns `null`). |
| **`Client_Dal.Update` Route Param** | 🟠 Logic | `Update(int id, Client curClient)` ignores `id` and binds `WHERE Id = @Id` from `curClient.Id`. |
| **City Save Validation Bypass** | 🟠 UI | In `TheMainPage.razor`, the visible `Edit City` / `Add New City` button sits outside `<EditForm>` and calls `SaveCity` directly via `@onclick`, bypassing `DataAnnotationsValidator`. |
| **City Name Regex** | 🟡 UX | `^[a-zA-Z]+$` blocks multi-word city names containing spaces (e.g., `"Tel Aviv"`, `"New York"`). |
| **Legacy Leftovers** | 🟡 Cleanup | `ClientsController.cs` carries unused `static List<Client>` + `SetCompleted`/`MoveUp`/`MoveDown` routes; `CityController.cs` has unused `static List<City>`; `Clients.API.http` still targets `/weatherforecast/`; `wwwroot/MainPaige.css` is unused; `Client.cs` retains `Start`/`End`/`IsComplete`/`updatesTIME_itemIsComplete_IF`. |
| **Minor Bugs & Typos** | 🟡 Polish | `City.cs` errors say `"First name is required"` / `"City name name"`; `TheMainPage.razor` has redundant `EditClient(editClient)` before `Update`, typo `"addind"`, unreachable status check in `CityService.Read()` after `EnsureSuccessStatusCode()`, hardcoded `https://localhost:7160` URLs, and folder typos `PROGECT` / `MainPaige.css`. |

---

## 🗺️ Possible Future Upgrades

- [ ] Hash passwords with **BCrypt / ASP.NET Core Identity** and remove plaintext password display from cards
- [ ] Add an official **`schema.sql`** script or migrate from LocalDB + Dapper to **EF Core Migrations**
- [ ] Fix **folder/CSS casing**, move **`WebApp_Clients.sln`** to the repo root, and switch `SaveCity` button inside `<EditForm>`
- [ ] Load API base URLs from **`appsettings.json`** and switch services to **`AddHttpClient<T>()`**
- [ ] Remove legacy `ToDoList` routes/fields, unused `MainPaige.css`, and fix `City.cs` regex & error text

---

<div align="center">

### 👨‍💻 Built by **Emanuel Binyamin**

<a href="https://github.com/Emanuelbinyamin"><img src="https://img.shields.io/badge/GitHub-Emanuelbinyamin-181717?style=for-the-badge&logo=github&logoColor=white" alt="GitHub" /></a>
<a href="https://github.com/Emanuelbinyamin/CLIENT_CITY_PROGECT"><img src="https://img.shields.io/badge/Source-CLIENT__CITY__PROGECT-6D28D9?style=for-the-badge&logo=github&logoColor=white" alt="Repository" /></a>

<br /><br />

<img width="100%" src="https://capsule-render.vercel.app/api?type=waving&height=115&section=footer&color=0:10b981,50:6d28d9,100:0f172a&animation=fadeIn" alt="Footer Banner" />

</div>
