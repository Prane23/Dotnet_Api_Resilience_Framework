# 🚀 .NET API Resilience Framework

A production‑grade  **.NET 10 Web API Template** showcasing advanced **error handling**, **logging**, **resilience patterns**, and **observability**.  
This project acts as a reference architecture for building **robust**, **fault‑tolerant**, and  **developer‑friendly** APIs.

A production‑ready  **.NET API template** focused on  **resilience, structured logging, observability**, and  **fault‑tolerant** API design.
This project demonstrates how to build stable, predictable, and diagnosable APIs using:

- Serilog (multi‑sink structured logging)
- Seq integration
- Correlation ID tracking
- Request/response body logging
- Global exception handling
- Polly‑based resilience policies
- Health checks
- Swagger/OpenAPI documentation
---

## 📌 Features

### 🔥 Rich Error Handling
- Centralized exception middleware
- Custom error response models
- ProblemDetails support
- Validation error formatting
- Graceful fallback for unhandled exceptions

### 🛡 Resilience Patterns (Polly)
- Retry policy with exponential backoff
- Circuit breaker pattern
- Timeout policy
- Fallback handlers
- Resilience pipeline wrappers

### 📝 Advanced Logging with Serilog
- JSON structured logs
- Request/Response logging middleware
- Sensitive data scrubbing
- Enriched logs (TraceId, SpanId, MachineName, User, Path, StatusCode)
- Console + file output
- Ready for Seq, ELK, Splunk, Grafana Loki

### 📡 Observability
- Per‑request correlation IDs
- TraceId & SpanId enrichment
- Logging middleware with response buffering
- Time‑taken metrics collected per request

### 🏛 Clean Architecture
- Clear separation of middleware, extensions, resilience policies, and API endpoints
- Extension‑based configuration 
- Plug‑and‑play components
- Docker support
---
## 📂 Project Structure
```
Dotnet_Api_Resilience_Framework
│
├── Middleware
│   ├── ErrorHandlingMiddleware.cs
│   ├── CorrelationIdMiddleware
│   ├── RequestResponseLoggingMiddleware.cs
│
├── Extensions
│   ├── PollyExtensions.cs
│
├── Models
│   ├── ApiError.cs
│   ├── UserRequest.cs
│
├── Controllers
│   ├── UsersController.cs
│   │
├── Utilities
│   ├── JsonScrubber.cs
│   │
│   │ 
└── README.md

```
## 🧩 How the Pipeline Works
**1. Serilog Initialization**
Configured at startup with:
   - Console sink
   - JSON file sink
   - Error‑only file sink
   - Seq sink
   - Enrichers (CorrelationId, MachineName, EnvironmentUserName)

**2. Correlation ID Middleware**
   - Adds a unique TraceId to:
   - Request headers
   - Response headers
   - All logs

**3. Request/Response Logging Middleware**
Logs:
   - HTTP method
   - Path
   - Headers
   - Request body
   - Response body
   - Execution time
     
**4. Global Error Handling Middleware**
   - Catches all unhandled exceptions and returns a consistent JSON error response.
     
**5. Resilience Policies**
   - Registered via: builder.Services.AddResiliencePolicies();
     
**6. Health Checks**
   - app.MapHealthChecks("/health");
     
**7. Swagger/OpenAPI**
   - https://localhost:7106/swagger/index.html
     
## 📊 Structured Logging with Seq
This project includes first‑class Seq support for real‑time structured logging.

▶️ Run Seq locally (using docker) 
 - Open UI: http://localhost:5341
 - Serilog configuration
   - .WriteTo.Seq("http://localhost:5341")
<img width="1844" height="490" alt="image" src="https://github.com/user-attachments/assets/9206a5db-bac6-4f2f-aacf-fa15ef78c84c" />
  - Dashboard
  <img width="1840" height="673" alt="image" src="https://github.com/user-attachments/assets/5b1b6870-a50d-4409-9110-838220bae41e" />
  
---
## 🌟 Why This Framework Matters
This project demonstrates how to build APIs that are:
 - Observable → you can see everything happening
 - Diagnosable → failures are easy to trace
 - Resilient → failures don’t crash the system
 - Production‑ready → logging, health checks, error handling 
---
## 🙌 Author
**Prashant**  
Building resilient .NET APIs | Observability, Logging & Fault‑Tolerance | Backend Engineering.
   
