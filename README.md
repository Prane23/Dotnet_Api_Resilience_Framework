# 🚀 .NET API Resilience Framework

A production‑ready **.NET 10 Web API** showcasing advanced **error handling**, **logging**, **resilience patterns**, and **observability**.  
This project acts as a reference architecture for building **robust**, **fault‑tolerant**, and **developer‑friendly** APIs.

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
