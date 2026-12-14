# AICyberInvestigator
### AI-Powered L2 Cyber Incident Investigation Platform

**A personal portfolio project exploring .NET backend engineering, incident correlation and AI-assisted investigation.**

> **Project status: Work in Progress**

## Overview

AICyberInvestigator is a standalone incident investigation platform designed to help Level 2 (L2) application support engineers identify potentially suspicious patterns across support incidents and authentication events.

The application aims to correlate incidents such as repeated access-denied errors and account lockouts with authentication evidence, including failed login attempts, source IP addresses, affected user accounts and timestamps.

A deterministic C# investigation engine will analyse the available evidence, while Azure OpenAI will provide structured, AI-assisted explanations to support investigation and escalation decisions.

The goal is to help L2 engineers investigate related incidents more efficiently and make evidence-based escalation decisions.

## Problem Statement

In application support environments, multiple tickets can arise from a common underlying issue.

For example:
- A sudden increase in access-denied incidents.
- Multiple user account lockouts.
- Repeated authentication failures.
- Several affected accounts associated with a common source IP address.

Investigating these tickets individually can make it difficult to identify relationships and recognise unusual patterns.

AICyberInvestigator aims to bring related incidents and authentication evidence together to support a more efficient investigation workflow.

## Key Objectives

- Identify clusters of related support incidents.
- Correlate support tickets with authentication events.
- Analyse failed login patterns, source IPs and affected accounts.
- Apply deterministic investigation rules before involving AI.
- Generate structured AI-assisted investigation summaries.
- Provide evidence and findings through an intuitive dashboard.
- Support human-reviewed escalation decisions.

## Technology Stack

| Area | Technologies |
|---|---|
| Backend | C#, ASP.NET Core Web API, .NET 10 |
| Architecture | Clean Architecture, Dependency Injection |
| Database | SQL Server, Entity Framework Core |
| API | REST APIs, Swagger / OpenAPI |
| Frontend (Planned) | React, TypeScript |
| AI (Planned) | Azure OpenAI, structured outputs |
| Retrieval (Planned) | Embeddings, Azure AI Search, RAG |
| Testing | xUnit, integration testing |
| Development | Visual Studio, Git, GitHub, GitHub Copilot |

## Architecture

The solution follows Clean Architecture principles, separating core business concepts, application workflows, infrastructure and API concerns.

```text
AICyberInvestigator
│
├── AICyberInvestigator.Api
│   └── Controllers
│
├── AICyberInvestigator.Application
│   ├── Interfaces
│   ├── Services
│   ├── DTOs
│   └── UseCases
│
├── AICyberInvestigator.Domain
│   ├── Entities
│   ├── Enums
│   └── BusinessRules
│
├── AICyberInvestigator.Infrastructure
│   ├── Data
│   ├── Repositories
│   └── AI
│
├── AICyberInvestigator.Worker
│
└── AICyberInvestigator.UnitTests
```

### Architectural Principles

- Domain contains core entities and business concepts.
- Application coordinates use cases and defines required interfaces.
- Infrastructure implements data access and external integrations.
- API exposes application functionality through HTTP endpoints.
- Dependency Injection manages application dependencies.
- Repository abstractions help separate data access from business workflows.

## Current Implementation

The following backend foundations have been implemented:

- [x] .NET 10 solution and project structure.
- [x] Clean Architecture project references.
- [x] Domain entities: Incident and AuthenticationEvent.
- [x] Domain enums for incident types, statuses and authentication events.
- [x] Application DTOs and IncidentService.
- [x] IIncidentRepository abstraction.
- [x] Entity Framework Core integration.
- [x] SQL Server provider and database context.
- [x] IncidentRepository implementation.
- [x] Database creation through EF Core migrations.
- [x] ASP.NET Core API controller.
- [x] Dependency Injection configuration.
- [x] Swagger API documentation and endpoint verification.
- [x] Initial GET endpoints for retrieving incidents.

### Current API Endpoints

| Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/incidents` | Retrieve all incidents |
| GET | `/api/incidents/{id}` | Retrieve an incident by ID |

The API has been tested through Swagger, including successful retrieval of an empty incident collection from the database.

## Planned Development

The project is being developed incrementally.

### Phase 1 – Backend and Data Integration
- Authentication event repository.
- Synthetic incident and authentication data.
- Incident and authentication event correlation.
- SQL Server database development.

### Phase 2 – Investigation Engine
- Detect incident spikes within configurable time windows.
- Identify repeated failed authentication attempts.
- Correlate source IP addresses across affected accounts.
- Identify suspicious patterns using deterministic C# rules.
- Produce evidence-based investigation outcomes.

### Phase 3 – Frontend
- React and TypeScript dashboard.
- Incident listing and filtering.
- Investigation detail view.
- Evidence visualisation.
- Investigation reports.

### Phase 4 – AI Integration
- Azure OpenAI integration.
- Structured investigation summaries.
- Evidence-grounded AI explanations.
- Retrieval-Augmented Generation (RAG) using relevant investigation documentation.
- Controlled function calling through approved .NET services.

### Phase 5 – Quality and Deployment
- Unit and integration testing.
- API validation and error handling.
- GitHub Actions CI/CD.
- Azure deployment.
- Application monitoring and logging.

## Investigation Outcomes

The intended investigation engine will support three outcomes:

1. **Potential cyber activity** – Evidence indicates patterns that warrant further security investigation.
2. **No cyber indicators identified** – No relevant indicators were identified in the available evidence.
3. **Inconclusive** – Available evidence is insufficient to reach a meaningful conclusion.

AI-generated explanations will be grounded in investigation findings. Final escalation decisions remain with the human engineer.

## Data and Security

- The project uses synthetic incident and authentication data for demonstration.
- No real customer, employee or organisational security logs are intended for the public repository.
- Source IP addresses and authentication events in demonstrations will be fictional.
- Secrets and credentials should be managed outside source control.
- The application is designed as an investigation-support tool, not an automated remediation or threat-blocking system.

## Project Scope

AICyberInvestigator is a standalone application and does not currently depend on Splunk, ServiceNow or Dynatrace.

Future versions may support integrations with external incident-management platforms, authentication providers and monitoring systems through approved APIs or other data-ingestion mechanisms.

## About This Project

This project is being developed as a practical exploration of modern backend engineering and AI-assisted application development.

It focuses on applying:

- Maintainable .NET application architecture.
- REST API development and integration.
- Relational database design and data access.
- Asynchronous programming and dependency injection.
- Deterministic business logic and evidence correlation.
- Practical AI integration with human oversight.
- Testing, version control and continuous improvement.

The implementation is ongoing, with features added and validated incrementally.

---

**Repository:** [AICyberInvestigator](https://github.com/Hema0412/AICyberInvestigator)

**Built with:** C# | ASP.NET Core | .NET 10 | SQL Server | Entity Framework Core | React (planned) | Azure OpenAI (planned)
