# Webshop - Full Stack AI-generated E-commerce Application

A modern webshop built with .NET 9 backend and React TypeScript frontend, featuring comprehensive automated testing.

## 🚀 Quick Start

### Prerequisites
- .NET 9 SDK
- Node.js 18+ and npm
- SQL Server or LocalDB (for production) / InMemory DB (for development)

### Build and Test Everything

**Recommended approach** - Run all automated tests and build:

```powershell
.\scripts\build-with-tests.ps1
```

This executes:
- ✅ Backend unit tests (Core, API, Infrastructure)
- ✅ Backend integration tests (API, Infrastructure)
- ✅ Backend API tests
- ✅ Frontend unit tests
- ✅ Frontend component tests (UI components)
- ✅ Frontend integration tests
- ✅ Builds Backend solution
- ✅ Builds Frontend application

---

## 📋 Test Scripts

All scripts are located in the `scripts/` directory.

### Run Tests Only (No Build)

```powershell
.\scripts\run-tests-on-build.ps1
```

Runs all unit, integration, API, and component tests without building.

### Run E2E Tests

```powershell
.\scripts\run-e2e.ps1
```

Starts backend API and runs Playwright E2E tests. Use before releases or after major changes.

**Options:**
```powershell
.\scripts\run-e2e.ps1 -Headed       # Run in visible browser
.\scripts\run-e2e.ps1 -BackendPort 5000  # Custom backend port
```

---

## 🧪 Test Policy

Our automated testing strategy:

| Test Type | When to Run | Command |
|-----------|-------------|---------|
| **Unit Tests** | Every build | Included in `build-with-tests.ps1` |
| **Integration Tests** | Every build | Included in `build-with-tests.ps1` |
| **API Tests** | Every build | Included in `build-with-tests.ps1` |
| **Component Tests** | Every build | Included in `build-with-tests.ps1` |
| **E2E Tests** | Before releases & after big changes | `.\scripts\run-e2e.ps1` |

**Total Test Coverage:**
- Backend: 47+ tests (unit, integration, API)
- Frontend: 198+ tests (unit, component, integration)
- E2E: 20+ Playwright scenarios

---

## 🏃 Running the Application

### Backend API

```powershell
cd Backend\Webshop.Api
dotnet run
```

API runs on: `http://localhost:5275`

### Frontend

```powershell
cd Frontend\web
npm install
npm run dev
```

Frontend runs on: `http://localhost:5173`

**Note:** Frontend automatically proxies `/api` requests to the backend.

---

## 🏗️ Project Structure

```
Webshop/
├── Backend/
│   ├── Webshop.Api/              # ASP.NET Core Web API
│   ├── Webshop.Core/             # Domain entities & abstractions
│   ├── Webshop.Infrastructure/   # EF Core, services, DI
│   ├── Webshop.*.UnitTests/      # Unit tests for each layer
│   └── Webshop.*.IntegrationTests/ # Integration & API tests
├── Frontend/
│   └── web/
│       ├── src/
│       │   ├── api/              # API client layer
│       │   ├── components/       # React components
│       │   ├── pages/            # Page components
│       │   └── test/             # Test setup & mocks
│       └── e2e/                  # Playwright E2E tests
└── scripts/
    ├── build-with-tests.ps1      # Main build script (recommended)
    ├── run-tests-on-build.ps1    # Run tests only
    └── run-e2e.ps1               # E2E test runner
```

---

## 🔧 Development Workflow

### Standard Development Build

```powershell
# 1. Run all tests + build
.\scripts\build-with-tests.ps1

# 2. Start backend (in one terminal)
cd Backend\Webshop.Api
dotnet run --no-build

# 3. Start frontend (in another terminal)
cd Frontend\web
npm run dev
```

### Before Committing / Releasing

```powershell
# 1. Run full test suite including E2E
.\scripts\build-with-tests.ps1
.\scripts\run-e2e.ps1

# 2. Verify everything passes
```

---

## 📦 Manual Commands (Alternative)

If you prefer running commands separately:

### Backend

```powershell
cd Backend

# Run tests
dotnet test Webbshop.sln

# Build
dotnet build Webbshop.sln

# Run API
dotnet run --project Webshop.Api
```

### Frontend

```powershell
cd Frontend\web

# Install dependencies
npm install

# Run tests
npm run test:all              # Unit + component + integration
npm run test:unit             # Unit tests only
npm run test:component        # Component tests only
npm run test:integration      # Integration tests only
npm run test:e2e              # E2E tests (requires backend running)

# Build
npm run build                 # Automatically runs tests first (prebuild hook)

# Run dev server
npm run dev
```

---

## 🎯 Key Features

### Backend
- Clean Architecture (Core, Infrastructure, API layers)
- EF Core with SQL Server & InMemory providers
- Bulk discount pricing (tiered: 5%, 10%, 15%)
- Tax calculation (25% VAT)
- Discount code validation
- Payment & email service integration
- Comprehensive test coverage

### Frontend
- React 19 with TypeScript
- React Router for navigation
- Axios for API communication
- Mock Service Worker (MSW) for testing
- Vitest + React Testing Library
- Playwright for E2E testing
- Real-time cart with bulk discount hints
- Responsive checkout flow

---

## 📝 Configuration

### Backend (Development)
- Uses InMemory database by default
- Configure in: `Backend/Webshop.Api/appsettings.Development.json`
- Set `ConnectionStrings:UseInMemoryDatabase` to `"false"` to use SQL Server

### Backend (Production)
- Edit `Backend/Webshop.Api/appsettings.json`
- Set SQL Server connection string in `ConnectionStrings:DefaultConnection`

### Frontend
- API base URL configured via Vite proxy
- Playwright config: `Frontend/web/playwright.config.ts`
- Test configs: `vitest.config.ts`, `vitest.component.config.ts`, `vitest.integration.config.ts`

---

## 🆘 Troubleshooting

### Port Already in Use
```powershell
# Kill backend process on port 5275
taskkill /F /IM dotnet.exe

# Kill frontend process on port 5173
taskkill /F /IM node.exe
```

### Tests Failing
```powershell
# Clean and rebuild
cd Backend
dotnet clean
dotnet build

cd ..\Frontend\web
npm run test:all
```

### E2E Tests Timeout
- Ensure backend API is running on port 5275
- Frontend dev server starts automatically (Playwright webServer)
- Check `scripts\run-e2e.ps1` for automatic setup

---

## 📊 CI/CD Ready

This project is ready for CI/CD integration with:
- GitHub Actions
- Azure DevOps
- GitLab CI/CD

The scripts can be adapted to run in any CI environment with PowerShell support, or converted to bash for Linux runners.

---

## 📚 Learn More

- **Backend README:** `Backend/README.md`
- **Frontend README:** `Frontend/web/README.md`
- **Test Strategy:** Document test strategy and frequencies in your project documentation
- **.NET Documentation:** https://docs.microsoft.com/dotnet/
- **React Documentation:** https://react.dev/
- **Playwright Documentation:** https://playwright.dev/

---

## 👤 Author

Jessica Campbell  
Repository: https://github.com/jesscampb/Webshop

---

## ✨ Summary

**To build and test everything:**
```powershell
.\scripts\build-with-tests.ps1
```

**To run E2E tests:**
```powershell
.\scripts\run-e2e.ps1
```

That's it! 🎉
