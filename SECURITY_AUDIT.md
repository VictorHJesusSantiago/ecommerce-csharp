# Security and architecture audit — ecommerce-csharp

**Audit date:** 2026-12-01  
**Scope:** `C:\Users\victo\Documents\projects_github\ecommerce-csharp`  
**Method:** file inventory plus static source/configuration review across the 20 requested domains. No build, tests, database, container, or live deployment was run.

## Result

- **CRITICAL:** 0 identified.
- **HIGH:** 12 findings fixed in code/configuration during this audit sequence.
- **MEDIUM:** 8 findings remain in the backlog below.
- **LOW / NIT:** 0 separately tracked.
- **Release readiness:** not ready for production checkout. Account issuance, order creation, tax, shipping, and payment providers are not configured; the application returns explicit `501 Not Implemented` responses on those paths.

The working-tree inventory contains **482 current project files** outside `.git`, `bin`, `obj`, `node_modules`, `.vs`, and `TestResults`; the coverage manifest contains one row per current file in that inventory. The previous audit snapshot listed 488 non-generated files; removals and additions changed the current inventory. Of the excluded files, 107 are Git metadata and 106 are `bin`/`obj` build outputs. Generated/build output was not treated as source coverage.

The six `appsettings.*.json` files and the previously modified README files were preserved. The existing untracked `CLAUDE.md` was appended to rather than replaced. Historical .NET 8 configuration and .NET 10 Roslyn results in that file predate this update and are not current verification.

## Fixed HIGH findings

| ID | Domain | Finding and correction |
|---|---|---|
| H01 | Package/component lifecycle | .NET 8 had reached end of support. Project targets, containers, CI, and deployment references were moved to .NET 10. |
| H02 | API design | Several unimplemented handlers/controllers returned fake success data. They now fail explicitly with HTTP 501 until a real provider or implementation exists. |
| H03 | Database/financial integrity | Checkout accepted a client-supplied discount and used invented tax/shipping values. Order creation and tax calculation now fail closed; coupon application no longer claims success without validation. |
| H04 | Database/business integrity | Order status updates allowed invalid transitions and cancellation outside the domain rule. Transitions are checked and cancellation calls the domain invariant. |
| H05 | Access control | Authenticated cart routes accepted a caller-chosen `X-Session-Id`. Cart operations now require a parseable authenticated user ID and ignore that header. |
| H06 | Input validation | Cart validators targeted duplicate validator-namespace DTOs and quantity checks could be bypassed. Validators now target canonical DTOs; the service enforces quantity and stock limits itself. |
| H07 | OWASP/path handling | An unsafe duplicate local storage implementation was removed. The retained storage path checks containment and unsupported presigned URLs fail instead of returning fake URLs. |
| H08 | Authorization | User-scoped order SignalR group access and client-originated order status broadcasts lacked ownership/role checks. Hub access now requires authentication, order ownership for joins, and administrator/manager role for status broadcasts. |
| H09 | Authentication/cryptography | JWT startup could accept incomplete issuer/audience configuration and there was no global authenticated-user fallback. Strong key length, issuer, audience, signature/lifetime validation, and fallback authorization are required. |
| H10 | Web security | Web authentication cookies, logout, antiforgery, and account mutation paths were hardened; fake account changes return 501 and logout signs out the cookie scheme. |
| H11 | Deployment security | Default/guest credentials and unsafe deployment secret patterns were removed or replaced by environment/secret examples; production SQL configuration requires trusted TLS. |
| H12 | Performance/scalability | Product and order list paths loaded full result sets before paging. Queries now count and page in the repository, and service boundaries clamp page sizes. |

### Public API compatibility

Previously fake-success operations now return 501. This is a deliberate response-contract change for callers that consumed placeholder data. Keep the 501 behavior while implementing real handlers; publish the capability status in OpenAPI, introduce real provider-backed behavior behind an explicit feature switch or a versioned route, support a transition window for clients, and remove the placeholder contract only after clients migrate. Do not restore success-shaped fake data during rollout.

## Remaining backlog

1. **Release gate:** implement authentication issuance, payment, tax, shipping, inventory reservation, and transactional order creation before using the application as a storefront.
2. **M03:** paginate review reads and enforce one helpfulness vote per `(ReviewId, UserId)` at the database boundary.
3. **M07:** add an explicit transaction and outbox for future multi-write checkout workflows.
4. **M02:** replace process-local cache/message bus where shared or durable behavior is required across replicas.
5. **M04:** map failed `ApiResponse` values to matching HTTP status codes consistently; several read/clear paths still return 200 with an error body.
6. **M05:** make the Web readiness endpoint verify the dependencies required to serve traffic.
7. **M06:** replace `GetHashCode()` product-search cache keys with stable keys derived from normalized filters.
8. **M08:** profile substring product search on production-sized data and add a suitable full-text index if plans justify it.
9. **M01:** consolidate the similar legacy domain models excluded by `Ecommerce.Domain.csproj` after verifying active consumers.
10. **Verification gap:** compile and run existing tests against .NET 10 before release. This audit did not run builds or tests.

## 20-domain summary

| Domain | CRITICAL | HIGH | MEDIUM | LOW | NIT | Status |
|---|---:|---:|---:|---:|---:|---|
| 1. Coding Principles & Smells | 0 | 0 | 0 | 0 | 0 | Audited |
| 2. SOLID, GRASP & OOP | 0 | 0 | 0 | 0 | 0 | Audited |
| 3. Functional Programming | 0 | 0 | 0 | 0 | 0 | Audited |
| 4. Refactoring | 0 | 0 | 1 | 0 | 0 | Audited |
| 5. Package & Component Principles | 0 | 1 | 0 | 0 | 0 | Audited |
| 6. Design Patterns (GoF) | 0 | 0 | 0 | 0 | 0 | Audited |
| 7. Concurrency Patterns & PoEAA | 0 | 0 | 0 | 0 | 0 | Audited |
| 8. Architecture Principles/Styles | 0 | 0 | 0 | 0 | 0 | Audited |
| 9. DDD Strategic & Tactical | 0 | 0 | 0 | 0 | 0 | Audited |
| 10. Enterprise Integration | 0 | 0 | 1 | 0 | 0 | Audited |
| 11. API Design | 0 | 1 | 1 | 0 | 0 | Audited |
| 12. Database Principles | 0 | 2 | 1 | 0 | 0 | Audited |
| 13. Security & OWASP | 0 | 3 | 1 | 0 | 0 | Audited |
| 14. Auth, AuthZ & Cryptography | 0 | 2 | 0 | 0 | 0 | Audited |
| 15. Performance & Scalability | 0 | 1 | 2 | 0 | 0 | Audited |
| 16. Concurrency & Parallelism | 0 | 0 | 0 | 0 | 0 | Audited |
| 17. Testing Principles | 0 | 0 | 0 | 0 | 0 | Static only; no tests run |
| 18. DevOps, SRE, 12-Factor, µSvc | 0 | 1 | 0 | 0 | 0 | Audited |
| 19. Frontend, Web Perf & A11y | 0 | 1 | 0 | 0 | 0 | Audited |
| 20. Observability, Data & ML | 0 | 0 | 1 | 0 | 0 | Audited; ML N/A |
| **TOTAL** | **0** | **12** | **8** | **0** | **0** | **NEEDS WORK** |

The counts above are audit findings: fixed HIGH items remain in the historical fix ledger, while MEDIUM items remain open. The 501 release gate and unrun verification are stated separately so the totals do not imply a production-ready application.

## Coverage

`docs/AUDIT_FILE_COVERAGE.tsv` records the current inventory, type, review state, finding references, and SHA-256 per file. It includes current source, tests, configuration, deployment, documentation, and static assets; `.git`, `bin`, and `obj` outputs are excluded. The report and manifest are audit artifacts and are not self-listed in the manifest.

`git diff --check` was used as a whitespace check. It is not a build, test, security scan, or runtime verification.
