# BerthPlannerRemote — Phase 3, Question 2(b)

A separate ASP.NET Core MVC remote client targeting .NET 9. It does NOT use Entity Framework or connect directly to SQL Server. It sends HTTP requests to the main BerthPlannerMVC Web API through one typed HttpClient.

## Open and run
1. Extract this ZIP, then open BerthPlannerRemote.csproj in Visual Studio.
2. Start the main BerthPlannerMVC project with the Web API implemented by the teammate responsible for Q2(a).
3. Change Api:BaseUrl in appsettings.json to the main project's HTTPS URL if different (default https://localhost:7145/).
4. Run this project using the https launch profile, on https://localhost:7245.
5. Use Vessels and Berth Requests to search, add, edit and delete/cancel records. The main API is responsible for authorization, booking rules, data validation and persistence; this client validates its forms too.

If your development HTTPS certificate is untrusted, use the standard development certificate setup on your machine rather than disabling certificate validation.

## Proposed API contract (confirm with Q2(a) teammate)
All successful list GETs return JSON arrays and individual GETs return a JSON object. POST/PUT/DELETE return any successful 2xx status, with server errors using non-2xx HTTP status codes. Route paths can be changed independently in appsettings.json.

| Method | Path | JSON request |
|---|---|---|
| GET | /api/vessels?search=term | — |
| GET | /api/vessels/{id} | — |
| POST | /api/vessels | Vessel JSON |
| PUT | /api/vessels/{id} | Vessel JSON including vesselId |
| DELETE | /api/vessels/{id} | — |
| GET | /api/berths | — |
| GET | /api/requests?search=term | — |
| GET | /api/requests/{id} | — |
| POST | /api/requests | Request JSON |
| PUT | /api/requests/{id} | Request JSON including requestId |
| DELETE | /api/requests/{id} | — |

Vessel example:
```json
{"vesselId":0,"imonumber":"9321483","vesselName":"Oman Star","length":180,"draft":9.5,"cargoType":4,"agentName":"Ahmed Ali","agentEmail":"ahmed@example.com"}
```
Request example (use future booking dates when testing):
```json
{"requestId":0,"vesselId":1,"berthId":1,"arrivalTime":"2027-01-02T10:00:00","departureTime":"2027-01-02T16:00:00"}
```
Berth records contain berthId, berthName, maxLength, maxDepth, status (0 = available). Request results additionally contain status (0 = pending, 1 = approved, 2 = rejected), supervisorNote, and optionally vesselName/berthName or nested vessel/berth objects. The client hides edit/cancel for non-pending records, but authorization and status rules MUST be enforced on the API server.

The proposed contract assumes numeric status/cargo fields, ordinary array JSON responses and these REST routes. If the final API uses a different JSON shape, adjust DTOs and BerthApiClient. If the API requires authenticated agent access, agree on how the remote client authenticates before deploying it; this starter does not implement authentication or bypass it.

## Test after integration
- Start both projects and confirm vessel list renders from the API.
- Search for an existing IMO/name; create a new test vessel with a unique IMO, edit it, and delete it.
- Submit a valid future berth request for a suitable available berth; search, edit and cancel only a pending request.
- Confirm the changes in the main MVC application, using test data.
- Stop the API and check that the remote application shows a readable connection failure.

No API server, mock data or SQL credentials are included. This project must be tested against your team's actual API before submission.
