# MSW (Mock Service Worker) Setup

This directory contains the Mock Service Worker (MSW) configuration for integration tests.

## Files

### `handlers.ts`
Defines mock API endpoints and their responses. Includes:
- **GET /api/Products** - List products with search and price filters
- **GET /api/Products/:id** - Get single product by ID
- **POST /api/Orders** - Create a new order
- **POST /api/Discounts/validate** - Validate discount codes

### `server.ts`
Sets up the MSW server instance with all handlers.

### `msw-setup.integration.test.ts`
Verification tests to ensure MSW is configured correctly and intercepting HTTP requests.

## How It Works

1. **MSW intercepts HTTP requests** at the network level (before they leave the browser)
2. **Handlers match requests** by method and URL pattern
3. **Mock responses** are returned instead of hitting the real backend
4. **Tests use real frontend code** - API clients, utilities, and components all run normally

## Usage in Integration Tests

MSW is automatically set up in `src/test/setup.ts`:
- `beforeAll()` - Starts MSW server
- `afterEach()` - Resets handlers for test isolation
- `afterAll()` - Stops MSW server

### Basic Example

```typescript
// ProductList.integration.test.tsx
it('should load products from API', async () => {
  // MSW is already running - no mocks needed!
  render(<ProductList />);
  
  // Component makes real fetch() call
  // MSW intercepts and returns mock data
  // Component receives and displays data
  
  await waitFor(() => {
    expect(screen.getByText('Laptop Pro')).toBeInTheDocument();
  });
});
```

### Override Handlers for Specific Tests

```typescript
import { server } from '../test/mocks/server';
import { http, HttpResponse } from 'msw';

it('should handle API errors', async () => {
  // Override handler for this test only
  server.use(
    http.get('http://localhost:5000/api/Products', () => {
      return HttpResponse.json(
        { error: 'Server error' },
        { status: 500 }
      );
    })
  );
  
  render(<ProductList />);
  
  await waitFor(() => {
    expect(screen.getByText(/error/i)).toBeInTheDocument();
  });
});
```

## Mock Data

Mock products include:
- **Laptop Pro** - $1299.99
- **Wireless Mouse** - $49.99
- **Mechanical Keyboard** - $149.99

Valid discount codes:
- **SAVE10** - $10 off
- **WELCOME20** - $20 off
- **SUMMER20** - 20% off subtotal

## Benefits

✅ **Test real integration** - Frontend code makes actual HTTP requests  
✅ **Realistic testing** - Tests API clients + components working together  
✅ **Fast tests** - No real backend needed  
✅ **Deterministic** - Consistent mock data every time  
✅ **Easy debugging** - See actual request/response flow  

## Documentation

- [MSW Official Docs](https://mswjs.io/)
- [MSW with Vitest](https://mswjs.io/docs/integrations/node)
