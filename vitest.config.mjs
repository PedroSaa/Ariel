// Root vitest config — delegates to the UI project config.
// vitest v4 removed vitest.workspace.ts support; use `projects` in a root config instead.
export default {
  test: {
    projects: ['./ui/vitest.config.ts'],
  },
};
