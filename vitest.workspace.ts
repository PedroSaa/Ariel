// NOTE: vitest v4 removed support for vitest.workspace.ts files.
// Use vitest.config.mjs (or vitest.config.ts) with `test.projects` instead.
// This file is kept for documentation and forward-compatibility with older vitest versions.
//
// Equivalent config that IS used by v4:
//   vitest.config.mjs:
//     export default { test: { projects: ['./ui/vitest.config.ts'] } }
export default ['ui/vitest.config.ts'];
