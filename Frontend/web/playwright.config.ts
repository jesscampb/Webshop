import { defineConfig, devices } from '@playwright/test';

/**
 * Playwright E2E Test Configuration
 * Tests the full stack: Frontend (React) + Backend (ASP.NET Core API)
 */
export default defineConfig({
	testDir: './e2e',
	fullyParallel: false, // Run sequentially to avoid database conflicts
	forbidOnly: !!process.env.CI,
	retries: process.env.CI ? 2 : 0,
	workers: 1, // Single worker to maintain database state consistency
	reporter: 'html',
	timeout: 30000, // 30 seconds per test

	use: {
		baseURL: 'http://localhost:5173',
		trace: 'on-first-retry',
		screenshot: 'only-on-failure',
		video: 'retain-on-failure',
	},

	projects: [
		{
			name: 'chromium',
			use: { ...devices['Desktop Chrome'] },
		},
	],

	// Run local dev server before tests (optional - we're running it manually)
	// webServer: {
	//   command: 'npm run dev',
	//   url: 'http://localhost:5173',
	//   reuseExistingServer: !process.env.CI,
	// },
});
