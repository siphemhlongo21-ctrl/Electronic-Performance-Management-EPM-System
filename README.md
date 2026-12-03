# Electronic Performance Management (EPM) System: Assessment and Improvement Roadmap

> A structured technical review of a six-repository performance-management platform: what I found, why it matters, and how I would improve it.

| | |
|---|---|
| **Scope** | 6 repositories: core API and services, Angular client, Windows-authentication app, SQL Server database, Active Directory import job, trainer tool |
| **My role** | Technical reviewer: spot bad implementation in the code, the architecture and the database, then recommend fixes |
| **Deliverables** | One assessment workbook per repository, prioritised findings and the improvement roadmap below |
| **Stack** | C#, ASP.NET Web API, Entity Framework 6, SQL Server, Angular 7, NLog, Windows services |
| **This repo** | A sanitised copy of the source with each assessment next to the code it covers |

---

## 1. The system

EPM digitises the employee performance-management cycle for a municipal-government client.

- Managers and employees build **performance plans** from key performance areas, indicators, objectives, competencies and learning plans
- Plans pass through **multi-stage approval** and **periodic reviews** with comments and supporting file uploads
- Responsibilities can be **delegated**, and **exceptions** can be recorded against a review
- Plans can be **cloned** and **transferred** between employees
- **Notification groups** keep the right people informed as plans change stage
- Staff are **imported from Active Directory**; users sign in with **Windows authentication** or token-based login
- Key tables are tracked by **audit tables** populated by triggers

## 2. Architecture as found

```mermaid
flowchart LR
  A[Angular 7 client] --> B[Web API<br/>token authentication]
  B --> C[Service layer]
  C --> D[Repositories<br/>Entity Framework 6]
  D --> E[(SQL Server)]
  F[Notification<br/>Windows service] --> E
  G[Active Directory<br/>import job] --> E
```

The Windows-authentication application and the trainer tool sit alongside this core (see the repository map in section 8).

## 3. How I assessed it

- Each repository was reviewed against the client's **coding-standards template** (Phungela), producing one workbook per repository
- I extended the review beyond the template to cover **security, configuration management and database performance** (what slows relational operations down and how to speed them up)
- Every finding has an **observation** (evidence from the code), an **impact**, a **recommendation** and a **severity** (impact multiplied by likelihood)
- The review is blame-free: legacy decisions are judged against what was reasonable when they were made, and the focus is on the cheapest path to a safer, more maintainable system

## 4. Key findings

| # | Finding | Severity | Where |
|---|---|---|---|
| F1 | Secrets committed to source control | High | Core, AD import |
| F2 | Hard-coded encryption passphrase, duplicated across projects | High | Core, WinAuth |
| F3 | Production client configured for plain `http://` | Medium to High | Angular client |
| F4 | Legacy and unsupported client components | Medium to High | Angular client, trainer tool |
| F5 | Configuration sprawl and unfinished config transforms | Medium | Core, AD import, WinAuth, trainer tool |
| F6 | Audit implemented as one table and trigger per entity | Medium | Database |
| F7 | Stale generated code from different developer machines | Low to Medium | Core |

Severities are my judgement from the evidence in the code. The full lists, with row-level detail, are in each `Assessment/` workbook.

### F1. Secrets committed to source control
- **Observed:** connection strings with embedded SQL user ids and passwords in logging configuration files and T4 templates, plus a hard-coded SQL password in a template
- **Impact:** anyone with read access to the repository or its history can reach the databases, and credentials cannot be rotated without changing code
- **Recommendation:** remove secrets from the repositories; load them per environment from a secret store (protected configuration sections, a key vault or the platform's credential store); rotate every exposed credential; purge history; add secret scanning as a pre-commit hook and a CI gate

### F2. Hard-coded encryption passphrase, duplicated
- **Observed:** the same string-cipher helper exists in four files, each with a hard-coded passphrase marked "do not change", and the four copies hold **three different values**
- **Impact:** the key cannot be rotated, data encrypted by one component may not decrypt in another, and the key is exposed to everyone with source access
- **Recommendation:** one shared cryptography library; keys supplied from a secret store; a key identifier stored with each ciphertext so keys can be rotated; authenticated encryption (for example AES-GCM) in place of unauthenticated modes; and a check on whether reversible encryption is needed at all, since passwords should be hashed, not encrypted

### F3. Production client configured for plain HTTP
- **Observed:** the Angular production environment file points the client at an `http://` API endpoint
- **Impact:** tokens and personal data travel unencrypted
- **Recommendation:** HTTPS end to end with HSTS, and environment values injected at build or deploy time instead of committed

### F4. Legacy and unsupported components
- **Observed:** an Angular 7 client; jQuery 3.3.1 and ASP.NET Ajax scripts in the trainer tool (3.3.1 predates the jQuery 3.5.0 security fixes); a .NET Framework-era data layer (EF6 with an EDMX designer)
- **Impact:** unpatched client-side libraries, no vendor security updates and a shrinking talent pool
- **Recommendation:** a staged upgrade (supported Angular LTS first, replace or update jQuery, then plan a move to a supported .NET and EF Core behind the existing service layer), with dependency scanning in CI to stop drift

### F5. Configuration sprawl
- **Observed:** the logging configuration is duplicated across four projects with different hard-coded drive paths (`C:` in some, `E:` in others); the `Web.Debug` and `Web.Release` transforms in two projects still contain the template's sample connection string
- **Impact:** environment drift, fragile deployments and errors that only appear in one environment
- **Recommendation:** one shared logging package and configuration, paths and endpoints taken from configuration or environment variables, real per-environment transforms, and configuration validated in the pipeline

### F6. Audit through per-table triggers
- **Observed:** six audit tables, each with its own trigger, among 38 tables
- **Impact:** write amplification on busy tables, duplicated logic, and audit tables that drift whenever a column changes
- **Recommendation:** evaluate system-versioned temporal tables or a single generic audit mechanism; drive index and procedure tuning from real workload data (Query Store and execution plans), favouring set-based procedures and covering indexes on the review and plan lookups

### F7. Stale generated code
- **Observed:** two Entity Framework designer outputs generated on different developer machines sit in the same data project
- **Impact:** unclear which model is live, merge conflicts and dead code
- **Recommendation:** keep one model, regenerate from the T4 template, delete the stale output, and consider code-first migrations for future schema changes

## 5. What is already done well

A balanced review matters, and these are real strengths:

- Clear layering (API, services, repositories, Entity Framework) with the repository pattern
- The database is a **version-controlled project** with pre- and post-deployment scripts and reference-data scripts
- Stored procedures and table-valued parameters for bulk operations such as cloning and transferring plans
- An **audit trail** on key entities and a **password-history** table
- **Centralised structured logging** with NLog to both database and files
- **Token-based authentication** with refresh tokens

## 6. Improvement roadmap

| Phase | Timeframe | Actions | Outcome |
|---|---|---|---|
| **0. Stop the bleeding** | Days | Rotate every exposed credential; remove secrets from the repositories; switch the client to HTTPS; add secret scanning | No live secret in source control |
| **1. Consolidate** | Weeks | Single shared crypto library with externally supplied keys; shared logging configuration; delete stale generated code; update or remove vulnerable client libraries; dependency audit | One place to fix each concern |
| **2. Build a safety net** | 1 to 3 months | CI pipeline with build, unit tests, static analysis and a coding-standards gate; database performance baseline with Query Store; evaluate the audit redesign | Changes are verified automatically |
| **3. Modernise** | 3 to 12 months | Upgrade Angular; move to a supported .NET and EF Core; automated, repeatable deployments; health checks and observability | A supportable platform for the next several years |

**How I would measure success:** the secret scanner stays green; slowest-query times are baselined and then improved against that baseline; test coverage grows on the core services; the pipeline fails any change that breaks the coding standards.

## 7. Target state

```mermaid
flowchart LR
  A[Supported Angular client<br/>HTTPS only] --> B[Web API<br/>supported .NET]
  B --> C[Service layer]
  C --> D[Data access<br/>EF Core and stored procedures]
  D --> E[(SQL Server<br/>temporal audit)]
  K[Secret store] --> B
  P[CI/CD pipeline<br/>tests, scanning, standards gate] --> B
  O[Logging and health checks] --- B
```

## 8. Repository map

| Folder | Component | Stack |
|---|---|---|
| `01-EPM-Core` | Web API, service layer, entities, repositories, notification Windows service | C#, ASP.NET Web API, Entity Framework 6 (EDMX / T4), Repository pattern, NLog |
| `02-EPM-Client-Angular` | Single-page front end | Angular 7, TypeScript |
| `03-EPM-WinAuth` | Windows-authentication web application | C#, ASP.NET, Windows authentication |
| `04-EPM-Database` | Database project: tables, procedures, table-valued types, audit triggers, deployment scripts | SQL Server, T-SQL |
| `05-ActiveDirectoryImports` | Job that imports staff from Active Directory | C#, .NET, Active Directory |
| `06-EPM-TrainerTool` | Web tool supporting training on EPM | C#, ASP.NET, jQuery |

Each folder holds the sanitised source and an `Assessment/` sub-folder with my workbook for that component (open them in Excel).

## 9. Sharing this responsibly

This is client code, so I treated publishing it as a security task of its own:

- Connection strings, credentials, internal hostnames, internal package-feed URLs and developer machine paths were replaced with placeholders
- Build output, packages and configuration files that carry environment settings were excluded
- I verified the result in three ways: pattern scans for secrets and internal names, a value-based search for every known passphrase across code **and** the assessment workbooks, and a check for key files, binaries and credential-bearing files
- I recommended that every credential that had lived in the original source be rotated, whatever happens to this copy

The code is shared for portfolio purposes and is not intended to run as-is.

## 10. What this work demonstrates

- Reading and judging unfamiliar legacy code across a full stack (Angular, Web API, EF6, T4, T-SQL, Windows services)
- Risk-based prioritisation: severity, evidence, recommendation and a phased roadmap, not just a list of complaints
- Security awareness, including treating the act of publishing as a risk and verifying it
- Database performance thinking: where write cost and slow lookups come from, and how to measure before tuning
- Communicating findings so that both developers and managers can act on them
