# MIYCN â€” National Training & Verifiable Certification Infrastructure

[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Architecture](https://img.shields.io/badge/Architecture-Clean%20%2B%20CQRS-0A66C2)](#system-architecture)
[![Database](https://img.shields.io/badge/Database-SQL%20Server-CC2927?logo=microsoftsqlserver)](#technology-stack)
[![Cloud Storage](https://img.shields.io/badge/Cloud-AWS%20S3-FF9900?logo=amazons3)](#technology-stack)
[![CI/CD](https://img.shields.io/badge/CI%2FCD-GitHub%20Actions-2088FF?logo=githubactions)](#ci-cd--production-deployment)

An enterprise-grade **National Training, Competency Assessment, and Digital Credentialing Management Information System (MIS)** engineered to coordinate public-health capacity building for **Maternal, Infant, and Young Child Nutrition (MIYCN)** across **all 36 States and the FCT (37 jurisdictions) in Nigeria**.

Designed for institutional reliability under Federal Ministry of Health operational workflows, the platform manages end-to-end training lifecycles for **12,000+ healthcare practitioners, facilitators, and supervisors**, automating pre-/post-training evaluations, daily supervisory quality assurance, and **verifiable digital certificate issuance**.

---

## Key Operational & Scale Highlights

- **Nationwide Multi-State Deployment**: Built to coordinate concurrent training cohorts and batches across all **37 Nigerian states (36 States + FCT)** with state-level categorization and reporting (`StatesAndAbbreviation`, `TrainingCategory`, `Batch`).
- **12,000+ Practitioners & Automated Credentialing**: Manages high-volume participant enrollment, facilitator assignment, attendance tracking, competency scoring, and automated PDF/QR-verifiable certificate generation (`Rotativa.AspNetCore`).
- **Clean Architecture + CQRS (`MediatR`)**: Strict separation of concerns across `Domain`, `Application`, `Infrastructure`, external integration adapters (`AWS`, `PostmarkEmailService`, `XYZSMS`), and `MIYCN.UI`.
- **Zero-Secret Configuration & Automated CI/CD**: Hardened environment-variable secret injection (`.env` / `systemd` `EnvironmentFile`) paired with automated GitHub Actions deployment pipelines.

---

## System Architecture

```mermaid
flowchart TB
    subgraph Clients["Nationwide Users (36 States + FCT)"]
        P["Healthcare Participants"]
        F["Facilitators & State Coordinators"]
        S["Ministry Supervisors & Admins"]
        V["Public Certificate Verifiers"]
    end

    subgraph Edge["Linux VPS / Reverse Proxy"]
        NGINX["Nginx Reverse Proxy (TLS)"]
        UI["MIYCN.UI (ASP.NET Core 8 Razor Pages)"]
        API["MIYCN.API (REST Endpoints)"]
    end

    subgraph Core["Clean Architecture Core"]
        APP["Application Layer (CQRS / MediatR Commands & Queries)"]
        DOM["Domain Layer (Entities, DTOs & Repository Contracts)"]
        INF["Infrastructure Layer (EF Core 8 & Identity RBAC)"]
    end

    subgraph External["Data & Cloud Integrations"]
        SQL[("Microsoft SQL Server")]
        S3["Amazon AWS S3 (Media & Document Store)"]
        PM["Postmark (Transactional Email)"]
        SMS["XYZSMS Gateway (Bulk/OTP Alerts)"]
    end

    Clients --> NGINX
    NGINX --> UI
    NGINX --> API
    UI --> APP
    API --> APP
    APP --> DOM
    INF -. Implements .-> DOM
    APP --> INF
    INF --> SQL
    APP --> S3
    APP --> PM
    APP --> SMS
```

---

## Core Functional Modules

| Module / Area | Key Capabilities | Core Domain Entities |
|---|---|---|
| **Training & Cohort Governance** (`Areas/ITrainings`) | Multi-state training scheduling, sponsor/provider tracking, modular curriculum & timetables, batch allocation | `Training`, `TrainingCategory`, `Batch`, `Module`, `ModuleTopic`, `TimeTable`, `Sponsor`, `Provider` |
| **Participant & Facilitator Lifecycle** (`Areas/User`) | Bulk/individual onboarding, professional education & experience profiling, daily attendance & activity logs | `AppUser`, `TrainingParticipant`, `TrainingFacilitator`, `Attendance`, `DialyActivity`, `Education`, `Experience` |
| **Pre-Test & Post-Test Assessment Engine** | Standardized pre-training and post-training competency exams, automated grading, and progression analytics | `TrainingTest`, `TestCategory`, `TestSheet`, `UserTest` |
| **Supervisory QA & Daily Evaluations** | Structured daily trainee feedback and field supervisor compliance forms | `DialyEvaluationQuestion`, `DialyUserEvaluation`, `SupervisorSection`, `SupervisorTrainingForm` |
| **Verifiable Digital Certification** (`Areas/Certificate`) | Automated issuance of tamper-evident certificates upon meeting attendance and post-test thresholds, plus public lookup | `Certificate`, `ParticipantCertificateDto`, `Setting` |
| **Executive Analytics & Identity RBAC** (`Areas/Dashboard`, `Areas/Identity`) | Real-time national/state KPI dashboards, role-based access control, secure password recovery, and auditability | `AppRole`, `AdminDashboardDto`, `UserDashboardDto`, `Gallery` |

---

## Repository & Solution Structure

```text
MIYCN/
â”œâ”€â”€ .github/workflows/
â”‚   â””â”€â”€ deploy.yml                 # Automated CI/CD pipeline (Build, Publish & SSH/SCP to Linux systemd)
â”œâ”€â”€ src/
â”‚   â”œâ”€â”€ Domain/                    # Enterprise entities, enums, DTOs, and repository interfaces
â”‚   â”œâ”€â”€ Application/               # CQRS Commands, Queries, Handlers (MediatR), and DI extensions
â”‚   â”œâ”€â”€ Infrastructure/            # EF Core DbContext, SQL Server migrations, and repository implementations
â”‚   â”œâ”€â”€ API/                       # Companion ASP.NET Core Web API project
â”‚   â”œâ”€â”€ AWS/                       # Amazon S3 object storage service abstraction
â”‚   â””â”€â”€ PostmarkEmailService/      # Transactional email client & webhook models
â”œâ”€â”€ XYZSMS/                        # SMS notification & delivery status integration library
â”œâ”€â”€ UI/
â”‚   â””â”€â”€ MIYCN.UI/                  # Primary ASP.NET Core 8 Razor Pages web portal (186 Razor views across 6 Areas)
â”œâ”€â”€ tests/
â”‚   â””â”€â”€ Test/                      # Automated unit/integration test project
â”œâ”€â”€ .env.example                   # Sanitized environment variable template
â””â”€â”€ MIYCN.sln                      # Visual Studio Solution
```

---

## Technology Stack

- **Backend & Web Framework**: C#, .NET 8, ASP.NET Core Razor Pages & Web API
- **Architectural Pattern**: Clean Architecture, CQRS with `MediatR`, Repository Pattern
- **Data Persistence**: Entity Framework Core 8, Microsoft SQL Server
- **Authentication & Security**: ASP.NET Core Identity (`AppUser`, `AppRole`), Role-Based Access Control (RBAC), Environment-Isolated Secrets (`DotEnv`)
- **Cloud & Messaging**: Amazon Web Services (AWS S3), Postmark Transactional Email API, XYZSMS Gateway
- **Document Rendering**: `Rotativa.AspNetCore` (PDF Certificate & Report Generation)
- **DevOps & Hosting**: GitHub Actions CI/CD, Linux (`Ubuntu`), `systemd` service management, Nginx Reverse Proxy

---

## Local Development Setup

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Microsoft SQL Server (LocalDB, Express, or Developer Edition)

### 1. Clone the Repository
```bash
git clone https://github.com/SirP-TechHub-0904/MIYCN.git
cd MIYCN
```

### 2. Configure Environment Variables
Copy the sanitized `.env.example` template to `.env` in the solution root (and/or `UI/MIYCN.UI/.env`) and supply your local development credentials:
```powershell
Copy-Item .env.example UI/MIYCN.UI/.env
```
Required keys in `.env`:
```ini
ConnectionStrings__AppConnection=Server=localhost;Database=db_miycn_dev;Trusted_Connection=True;TrustServerCertificate=True;
PostmarkSettings__ServerToken=your_postmark_server_token_here
AwsConfiguration__AWSAccessKey=your_aws_access_key_here
AwsConfiguration__AWSSecretKey=your_aws_secret_key_here
Jwt__Secret=your_32_char_minimum_jwt_secret_here
```

### 3. Apply Database Migrations & Run
```bash
dotnet restore MIYCN.sln
dotnet build MIYCN.sln --configuration Release
dotnet ef database update --project src/Infrastructure --startup-project UI/MIYCN.UI
dotnet run --project UI/MIYCN.UI
```

---

## CI/CD & Production Deployment

Production deployments are automated via [`.github/workflows/deploy.yml`](.github/workflows/deploy.yml):
1. Compiles and publishes `MIYCN.UI` in `Release` configuration on `ubuntu-latest`.
2. Securely transfers artifacts over SSH/SCP using encrypted GitHub Actions Secrets (`HOSTINGER_SERVER_IP`, `HOSTINGER_SSH_USER`, `HOSTINGER_SSH_KEY`, `HOSTINGER_SSH_PORT`).
3. Preserves the server-resident `/var/www/miycn/.env` configuration file (`chmod 600`) and restarts the `miycn.service` `systemd` unit with zero secret exposure in source control.

---

## Author

**Peter Emeka Onwuka**  
Chief Technology Officer & Enterprise Systems Architect  
- GitHub: [@SirP-TechHub-0904](https://github.com/SirP-TechHub-0904)  
- LinkedIn: [Peter Emeka Onwuka](https://www.linkedin.com/in/onwuka-peter-emeka)

