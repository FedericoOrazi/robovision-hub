# RoboVision Hub — project guidelines

## Architecture
- `backend/`     ASP.NET Core + EF Core + PostgreSQL (pgvector)
- `cv-service/`  Python, FastAPI, vision model
- `ai-agent/`    Python, FastAPI, RAG + agent + evals
- `simulator/`   Python, simulated telemetry and frames
- `frontend/`    React + TypeScript + RTK Query
- Two domains on the same platform, robots and football matches, separated by
  interfaces (data source, detector, event rules).

## Conventions
- Code, comments, commits and documentation in English.
- Prefer the simplest solution that works. Every new piece of logic has tests.
- No secrets in the repo: `.env` is git-ignored.

## Portability (Windows, macOS, Linux)
- LF line endings, enforced by `.gitattributes`.
- No OS-specific scripts required: use `docker compose`, `dotnet` and `npm`.
- Multi-arch Docker images (amd64 + arm64).
- Configurable compute device (CUDA / MPS / CPU).
- No absolute paths in code.

## References
- Progress: `ROADMAP.md`
