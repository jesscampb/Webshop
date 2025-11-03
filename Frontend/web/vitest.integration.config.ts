import { defineConfig } from 'vitest/config';
import react from '@vitejs/plugin-react';

// https://vitejs.dev/config/
export default defineConfig({
  plugins: [react()],
  test: {
    // Only run integration tests
    include: ['src/**/*.integration.test.{ts,tsx}'],
    environment: 'jsdom',
    globals: true,
    testTimeout: 10000, // Integration tests may need more time
    setupFiles: ['./src/test/setup.ts'],
  },
});
