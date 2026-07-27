// Stub for @onlyoffice/document-editor-react — throws to trigger error boundary
// This file exists so Vite's import analysis can resolve the specifier at build time
// The actual OnlyOffice component is loaded when the real package is installed

const OnlyOfficeStub = () => {
  throw new Error(
    '@onlyoffice/document-editor-react is not installed. ' +
    'Run: npm install @onlyoffice/document-editor-react',
  );
};

export default OnlyOfficeStub;
