# RoboVision Hub — Roadmap

21 essential units, 20 minutes each, one verifiable result per unit.
Next to each unit: the guide chapter to read first.

- [x] U0 — Setup. Repo skeleton, CLAUDE.md, ROADMAP.md.

## Phase 1 — RoboVision Hub (16 units)

- [x] U1 — Repo, compose e CI. PostgreSQL parte con `docker compose up`, GitHub Actions compila. *Cap. 4*
- [ ] U2 — API .NET. Endpoint per robot e telemetria, salvati con EF Core. *Cap. 1*
- [ ] U3 — Primo test. Una `[Theory]` sulla regola della batteria. *Cap. 1*
- [ ] U4 — Simulatore. Script Python che invia telemetria ogni 5 secondi. *Cap. 5*
- [ ] U5 — CV service. YOLO pre-addestrato (Ultralytics) dietro `POST /detect`. *Cap. 5*
- [ ] U6 — Allarme. Il backend chiama `/detect` e apre un allarme sopra soglia. *Cap. 5*
- [ ] U7 — Pagina allarmi. Lista in React con RTK Query. *Cap. 9*

**Primo traguardo:** un frame diventa un allarme visibile nel browser.

- [ ] U8 — Dockerfile dei servizi. Backend e CV service con Dockerfile multi-stage nel compose: tutto parte con `docker compose up`. *Cap. 4*
- [ ] U9 — JWT e ruoli. Un endpoint riservato ad `Admin`, test su 401 e 403. *Cap. 2*
- [ ] U10 — RAG, ingestion. Manuali → chunk → embedding in pgvector. *Cap. 6*
- [ ] U11 — RAG, risposta. `/ask` risponde citando documento e sezione. *Cap. 6*
- [ ] U12 — Agente. Dato un allarme, legge i log e scrive una diagnosi JSON; registra token e costo di ogni chiamata. *Cap. 7*
- [ ] U13 — Evals. 10 casi, di cui 3 di prompt injection, e uno script che stampa il punteggio. *Cap. 8*
- [ ] U14 — Streaming. La diagnosi appare nella pagina parola per parola. *Cap. 11*

**Secondo traguardo:** l'allarme arriva con una diagnosi che cita le fonti, in streaming.

- [ ] U15 — PyTorch essenziale. Su Colab, il tutorial di transfer learning: tensori, loss, ciclo di training. *Cap. 5*
- [ ] U16 — README di RoboVision. Cosa fa, schema dell'architettura, GIF della demo, come si avvia. *Cap. 4*

**Terzo traguardo:** il repo è pronto da mostrare a un recruiter.

## Phase 2 — Vetrina (2 units)

- [ ] U17 — Ascensore PLC Omron. README, diagramma a stati, video. Solo i file di progetto, non il software Omron.
- [ ] U18 — Gioco Java Swing MVC. README e diagramma delle classi; tieni la storia dei commit.

Prima di pubblicare: permesso dei compagni per i progetti di gruppo, licenze del codice di terzi, niente materiale aziendale.

## Phase 3 — Sport Analytics (3 units)

- [ ] U19 — Interfacce comuni. Estrai `IDataSource` e `IDetector` dal codice robot; i test restano verdi. *Cap. 1*
- [ ] U20 — Dati partita. Eventi di una partita da StatsBomb Open Data in PostgreSQL (uso non commerciale, con attribuzione). *Cap. 3*
- [ ] U21 — Visione sulla partita. YOLO trova giocatori e pallone su un frame. *Cap. 5*

## Deep dives (optional, any order)

- [ ] Backend: login con Keycloak (cap. 2), SQL tuning su 500.000 righe (cap. 3), lavori in coda con Redis (cap. 11).
- [ ] Qualità e sicurezza: scansione Trivy delle immagini (cap. 4), tracing completo e cache delle chiamate LLM (cap. 11), evals a 20 casi.
- [ ] Frontend: routing, form con validazione e client tipizzato (cap. 9, 11); test E2E con Playwright.
- [ ] AI: server MCP sul backend, iterazione guidata dagli evals, report post-partita e pagina partita per Sport Analytics.
- [ ] Vetrina: test JUnit e CI per il gioco Java, robot in Unreal, drumpad Android, pipeline ML/CV dell'università.
- [ ] Cloud: Azure Container Apps o Kubernetes (cap. 10).
- [ ] Altre tecnologie: binario parallelo (PyTorch, TensorFlow, LlamaIndex, LangGraph, ROS 2, Spring Boot, Flask, Django, MongoDB, Azure, Kubernetes).
