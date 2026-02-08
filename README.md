# 🚀 .NET API Resilience Framework

A production‑grade  **.NET 10 Web API Template** showcasing advanced **error handling**, **logging**, **resilience patterns**, and **observability**.  
This project acts as a reference architecture for building **robust**, **fault‑tolerant**, and  **developer‑friendly** APIs.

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
│
└── README.md
```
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
    
---
## 🙌 Author
**Prashant**  
Building resilient .NET APIs | Observability  | Logging | Fault‑Tolerance 
   
