# RoboVision Hub

A small, modern SCADA-style platform: a .NET backend at the core, Python services for computer vision and AI diagnosis, and a React dashboard.

> Work in progress — see [ROADMAP.md](ROADMAP.md).

## Structure

| Folder | Stack | Purpose |
|---|---|---|
| `backend/` | ASP.NET Core, EF Core, PostgreSQL + pgvector | REST API, rules, alarms, auth |
| `cv-service/` | Python, FastAPI | Object detection on camera frames |
| `ai-agent/` | Python, FastAPI | RAG over manuals, diagnostic agent, evals |
| `simulator/` | Python | Simulated robot telemetry and frames |
| `frontend/` | React, TypeScript, RTK Query | Alarms and diagnosis dashboard |

## License

MIT
