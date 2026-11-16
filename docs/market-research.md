# Які технології просять у вакансіях (листопад 2026)

Джерела: вакансії з мого трекера `Vidhuky_na_vakansii.xlsx` плюс свіжий пошук на profesia.sk (Košice, «.NET», «junior C#») і в пошуковику.
Переглянуто **16 вакансій розробника**. З них 12 — це .NET/C#, 1 Python, 2 JS/Node, 1 вакансія без конкретного стеку. Вакансії продавця, BA і DevOps у підрахунок не входили.

## Частота в .NET-вакансіях (з 12)

| Технологія | Скільки разів | Висновок для проєкту |
|---|---|---|
| C# / .NET (Core, 8–9) | 12 | ✅ основа |
| **MS SQL Server** (MSSQL / T-SQL) | **9** | ✅ **беремо SQL Server, а не PostgreSQL** |
| ASP.NET / ASP.NET Core | 7 | ✅ |
| **REST API** (Web API) | 6 | ✅ бекенд робимо як REST API зі Swagger/OpenAPI |
| CI/CD (Azure DevOps ×4, TFS ×2, GitHub Actions ×1) | 7 | ✅ GitHub Actions: принцип той самий, і це безкоштовно |
| Автотести (unit + integration; xUnit, Moq) | 5 | ✅ xUnit + Moq + інтеграційні тести |
| Git | 5 | ✅ |
| Entity Framework / EF Core | 4 | ✅ |
| **Angular** (+ TypeScript) | 4 (усі в Кошицях: Siemens, Deutsche Telekom, Visma, Siemens Healthineers) | ✅ фронтенд на Angular |
| Azure (App Service, Functions, Key Vault, DevOps) | 4 | ✅ хостимо на безкоштовному Azure |
| Docker | 3 | ✅ SQL Server локально в Docker + Dockerfile |
| async, DI, structured logging | 2 | ✅ це й так частина ASP.NET Core; додаємо Serilog / Application Insights |
| Redis | 2 | ⏸ тільки senior/medior, для цього проєкту зайве |
| WPF / WinForms (desktop) | 2 | ⏸ можна потренувати на окремій утиліті (завантажувач плейлистів) |
| AI-асистенти (Copilot, Cursor, Claude Code) і рев'ю AI-коду | 1 (VISSIM, Košice) | ✅ мій спосіб роботи з ментором — це готова історія для співбесіди |
| Kafka, gRPC, SignalR, Elasticsearch, DDD, мікросервіси, Kubernetes | по 1 | ❌ senior-рівень, не зараз |

## Python (Zurich, Junior Python Developer)
Docker, PostgreSQL або MongoDB, Git, автотести, CI/CD, REST API (бажано FastAPI). Тобто ті самі «інженерні» навички, тільки іншою мовою. Усе, що я вивчу на цьому проєкті (Docker, CI/CD, тести, REST), перенесеться на Python.

## Головні висновки
1. Ринок Кошиць для .NET — це **C# + ASP.NET Core + SQL Server + Angular**. Майже всі вакансії з Angular саме з Кошиць.
2. Справжніх junior-вакансій мало. Більшість пише «2+ роки» або «підходить студентам». Тому живий проєкт з реальним користувачем такий важливий: він замінює «роки досвіду».
3. Від junior скрізь чекають тести, CI/CD і Git, а не лише вміння писати код.

## Джерела
- Вакансії з трекера: VISSIM (Software Developer, Košice), Codium (.NET medior), ACEQES, Moxymind, Deutsche Telekom IT Solutions (Senior .NET + Angular, Košice), Minebea (R&D software, Košice), Desktop Developer C#/WPF (Trenčín), datacruit: Talentinno junior .NET, FreeCon C#, ITjede .NET, Zurich Junior Python, GymBeam Node.js, Giovani Essenze frontend
- [Siemens: Junior .NET / ASP.NET Developer](https://jobs.anitab.org/companies/siemens-2/jobs/55335690-junior-net-asp-net-developer)
- [ESET: Junior C#/.NET Developer](https://hw.glich.co/jobboard/jobs/junior-cnumber-net-developer-at-eset-r9hery)
- [profesia.sk: Košice, .NET](https://www.profesia.sk/praca/kosice/?search_anywhere=.net)
