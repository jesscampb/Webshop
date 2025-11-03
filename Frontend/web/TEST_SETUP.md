# Frontend Testing Setup

## 📦 Installation Required

Before running tests, install the required packages:

```bash
npm install -D vitest @testing-library/react @testing-library/user-event @testing-library/jest-dom jsdom @vitest/ui
```

## 🛠️ Configuration Files Created

### 1. **vitest.config.ts** - Unit Test Configuration
- Runs only `*.test.ts` and `*.test.tsx` files
- Excludes `*.integration.test.tsx` files
- Uses jsdom environment for React component testing
- Globals enabled for `describe`, `it`, `expect`, etc.

### 2. **vitest.integration.config.ts** - Integration Test Configuration
- Runs only `*.integration.test.tsx` files
- 10 second timeout for slower tests
- Same jsdom environment

### 3. **src/test/setup.ts** - Test Setup File
- Extends Vitest's `expect` with jest-dom matchers
- Automatic cleanup after each test

### 4. **tsconfig.app.json** - TypeScript Configuration
- Added vitest/globals types
- Added @testing-library/jest-dom types

### 5. **package.json** - Test Scripts Added
- `npm test` - Run tests in watch mode
- `npm run test:unit` - Run only unit tests
- `npm run test:integration` - Run only integration tests
- `npm run test:all` - Run both unit and integration tests
- `npm run test:watch` - Run tests in watch mode
- `npm run test:coverage` - Run tests with coverage report
- `npm run test:ui` - Open Vitest UI

## 📁 File Naming Convention

```
*.test.ts / *.test.tsx          → Unit tests (fast, isolated)
*.integration.test.tsx          → Integration tests (slower, multiple components)
```

## 📝 Test Structure Template

```typescript
import { describe, it, expect, beforeEach } from 'vitest';
import { render, screen, fireEvent } from '@testing-library/react';
import ComponentName from './ComponentName';

describe('ComponentName', () => {
  describe('feature category', () => {
    it('should [expected behavior] when [condition]', () => {
      // Arrange - Setup test data
      
      // Act - Perform action
      
      // Assert - Verify outcome
    });
  });
});
```

## 🎯 Testing Phases Plan

### Phase 1: Utility Functions (15-20 tests)
- `src/utils/cart.test.ts`
- Pure functions, no dependencies

### Phase 2: API Client Functions (18-24 tests)
- `src/api/products.test.ts`
- `src/api/orders.test.ts`
- `src/api/discounts.test.ts`
- Mocked fetch calls

### Phase 3: Simple Components (14-18 tests)
- `src/components/ProductCard.test.tsx`
- `src/components/Navbar.test.tsx`
- Presentational components

### Phase 4: Complex Components (37-45 tests)
- `src/pages/ProductList.test.tsx`
- `src/pages/Cart.test.tsx`
- `src/pages/Checkout.test.tsx`
- Stateful components

### Phase 5: Pages/Routes (26-32 tests)
- Full page testing with mocked APIs

### Phase 6: Custom Hooks (8-10 tests)
- Hook testing if applicable

**Total Estimated: 118-149 unit tests**

## ✅ Verify Installation

After running `npm install`, verify the setup:

```bash
# Should show Vitest version
npx vitest --version

# Should run tests (none yet)
npm run test:unit
```

## 🚀 Ready to Start Testing!

Once packages are installed, start with Phase 1: Cart Utilities
