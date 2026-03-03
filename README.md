# Fullstack 6-Month Engineering Lab

A dual-track engineering lab for two engineers leveling up together over six focused months. One track uses .NET (C#/ASP.NET Core), the other uses Python (FastAPI/Django). Both share a React frontend plus common DevOps, architecture, and system-design practices.

## Philosophy
- Keep runnable code, documentation, and decision records separate.
- Balance execution (.cs/.py) with learning notes (.md) and architectural reasoning (ADRs).
- Track progress daily to build discipline and a portable knowledge base.
- Compare stacks weekly to strengthen cross-stack thinking.

## Repository Structure
```
fullstack-6-months/
├── README.md
├── docs/
│   ├── roadmap.md
│   ├── conventions.md
│   ├── adr/
│   │   ├── 001-why-monorepo.md
│   │   └── 002-docker-strategy.md
│   └── architecture-diagrams/
├── tracking/2026/03/
│   ├── 2026-03-03.md
│   └── 2026-03-04.md
├── knowledge-base/
│   ├── dotnet/
│   ├── python/
│   └── shared/
├── dotnet/
│   ├── Fullstack.sln
│   ├── src/
│   └── tests/
├── python/
│   ├── month01_cli_experiments/
│   └── month02-04_*
├── frontend/
├── shared/
│   ├── docker/
│   └── contracts/
└── .github/workflows/
```

## Where Learning Lives
| Folder | Purpose |
| --- | --- |
| `dotnet/` | Runnable .NET experiments, APIs, and tests |
| `python/` | Python CLI and API projects plus tests |
| `knowledge-base/` | Concept notes, comparisons, and bridge writeups |
| `tracking/` | Daily discipline logs with reflections |
| `docs/adr/` | Architecture decision records |
| `shared/contracts/` | OpenAPI specs / shared schemas |

## Daily Workflow
1. **Study & Document** – Capture theory, diagrams, and comparisons inside `knowledge-base/.../day-XX-*.md`.
2. **Build & Run** – Implement executable experiments under `dotnet/src` or `python/month*` and prove they run (`dotnet run`, `poetry run python main.py`, etc.).
3. **Test** – Use `dotnet test` or `poetry run pytest` to validate learning outcomes where possible.
4. **Log the Day** – Summarize focus, blockers, and PR links in `tracking/YYYY/MM/DD.md`.
5. **Bridge Weekly** – Contrast stacks inside `knowledge-base/shared/weekly-bridge/week-XX.md` to extract architectural insights.

## Shared Infrastructure
Shared services (Postgres, Redis, etc.) live in `shared/docker/docker-compose.yml`.

```bash
# start local infra
cd shared/docker
docker compose up -d

# stop everything
docker compose down
```

## Frontend
- Source: `frontend/app`
- Install deps: `npm install`
- Run locally: `npm run dev`
- Contracts consumed from `shared/contracts/`

## Architecture Decisions (ADR)
All major decisions are recorded under `docs/adr/`. Use the template to capture context, decision, and consequences for topics such as monorepo justification, Docker strategy, caching, messaging, etc.

## Continuous Integration
GitHub Actions (see `.github/workflows/`) run the following on each PR:
- Build and test .NET projects
- Lint/test Python projects
- Build the frontend bundle
- Enforce documentation/quality gates before merge

## Roadmap (6 Months)
| Month | Theme |
| --- | --- |
| 1 | Language fundamentals & runtime internals |
| 2 | Web APIs & clean architecture |
| 3 | Data layer & caching |
| 4 | Security & messaging |
| 5 | React frontend |
| 6 | DevOps & system design |

See `docs/roadmap.md` for detailed milestones.

## Conventions
- **Branches:** `dotnet/day-03-linq`, `python/day-03-generators`, etc.
- **Commits:** `day03: implement LINQ experiments`
- **PR Checklist:** tests, docs, ADR (when architectural) – specifics in `docs/conventions.md`.

## Git Hooks
Lightweight pre-commit reminders live in `.githooks/pre-commit`. Enable them once per clone:

```bash
git config core.hooksPath .githooks
```

Whenever staged `.cs` or `.py` files exist, the hook:
- Reminds you about best practices, debug log cleanup, and vulnerability checks (interactive prompts use `/dev/tty`).
- Warns if obvious debug helpers (e.g., `Debugger.Break`, `pdb.set_trace`) appear in the staged diff.
- Honors `SKIP_SIMPLE_PRECOMMIT=1` if you must bypass it temporarily (e.g., CI).

## Success Metrics
By the end of six months you should be able to:
- Ship production-grade APIs in both stacks
- Model relational data and caching strategies
- Implement authentication/authorization flows
- Operate queues, messaging, and observability
- Deploy via CI/CD and discuss trade-offs during system-design interviews

## Why This Repo Exists
This repo is an engineering growth system: a structured lab, discipline tracker, portfolio artifact, and cross-stack comparison engine aimed at senior-role or migration readiness.

## Contributors
- **.NET Track:** Backend & system-design focus
- **Python Track:** Backend & async/messaging focus

## Getting Started
```bash
git clone <repo-url>
cd fullstack-6-months

# bring up shared infra
docker compose -f shared/docker/docker-compose.yml up -d

# .NET track
cd dotnet
dotnet restore
dotnet build

# Python track
cd python/month01_cli_experiments
poetry install
```

## License
MIT (or add your preferred license text).
