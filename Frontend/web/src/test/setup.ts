import '@testing-library/jest-dom/vitest';
import { cleanup } from '@testing-library/react';

// Cleanup after each test (runs automatically for all tests)
afterEach(() => {
  cleanup();
});
