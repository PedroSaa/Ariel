# UI Atom Library Specification

## Purpose

Complete the atomic design atom-level component library with 9 missing atoms and 3 critical molecules, plus barrel exports.

## Requirements

### Requirement: Label Atom (REQ-04-01)

The system MUST provide a Label atom component that renders an HTML label element with Tailwind styling, supporting htmlFor, required indicator, disabled state, and variant sizes.

#### Scenario: Render label with text

- GIVEN the Label component with children "Nombre"
- WHEN rendered
- THEN "Nombre" appears in the DOM as a <label> element

#### Scenario: Required indicator

- GIVEN a Label with required={true}
- WHEN rendered
- THEN a red asterisk (*) appears next to the label text

#### Scenario: Disabled label

- GIVEN a Label with disabled={true}
- WHEN rendered
- THEN the label renders with reduced opacity (text-gray-400)

### Requirement: Icon Atom (REQ-04-02)

The system MUST provide an Icon atom component that renders an SVG icon from a named icon set, supporting size variants (sm/md/lg) and color prop. The component SHALL use forwardRef.

#### Scenario: Render icon by name

- GIVEN an Icon with name="search"
- WHEN rendered
- THEN an SVG element with role="img" and aria-label="search" is present

#### Scenario: Icon sizes

- GIVEN an Icon with size="sm"
- WHEN rendered
- THEN the icon has dimensions 16×16
- AND size="lg" renders at 24×24

### Requirement: Checkbox Atom (REQ-04-03)

The system MUST provide a Checkbox atom component that renders an HTML input[type=checkbox] with Tailwind styling, supporting checked state, onChange handler, label text, disabled state, and indeterminate state.

#### Scenario: Toggle checkbox

- GIVEN a Checkbox with checked={false}
- WHEN the user clicks the checkbox
- THEN onChange is called with checked=true

#### Scenario: Indeterminate state

- GIVEN a Checkbox with indeterminate={true}
- WHEN rendered
- THEN the checkbox displays a dash (indeterminate visual) instead of a checkmark

#### Scenario: Disabled checkbox

- GIVEN a Checkbox with disabled={true}
- WHEN rendered
- THEN the checkbox is not clickable and has reduced opacity

### Requirement: Radio Atom (REQ-04-04)

The system MUST provide a Radio atom component that renders an HTML input[type=radio] with Tailwind styling, supporting name, value, checked, onChange, label, and disabled. Breadcrumb, Label, etc.

#### Scenario: Select radio option

- GIVEN a Radio group with name="formato" and options [{value:"REC", label:"Recibido"}, {value:"MEM", label:"Memo"}]
- WHEN the user clicks "Memo"
- THEN onChange is called with value="MEM"

#### Scenario: Disabled radio

- GIVEN a Radio with disabled={true}
- WHEN rendered
- THEN the radio cannot be selected and has reduced opacity

### Requirement: Toggle Atom (REQ-04-05)

The system MUST provide a Toggle atom component (switch-style) that renders an accessible toggle button with aria-pressed, supporting checked, onChange, label, disabled, and size variants (sm/md).

#### Scenario: Toggle on/off

- GIVEN a Toggle with checked={false}
- WHEN the user clicks the toggle
- THEN onChange is called with checked=true
- AND the visual switch animates to the "on" position

#### Scenario: Keyboard accessibility

- GIVEN a focused Toggle
- WHEN the user presses Space or Enter
- THEN onChange is called, toggling the state

### Requirement: Tooltip Atom (REQ-04-06)

The system MUST provide a Tooltip atom component that shows a popup on hover/focus, supporting content, position (top/bottom/left/right), and delay. The tooltip SHALL be accessible (aria-describedby).

#### Scenario: Show tooltip on hover

- GIVEN a Tooltip wrapping a Button with content="Delete this document"
- WHEN the user hovers over the Button
- THEN "Delete this document" appears in a popup near the button

#### Scenario: Keyboard accessibility

- GIVEN a Tooltip wrapping a Button
- WHEN the Button receives keyboard focus
- THEN the tooltip content is shown
- AND aria-describedby links the trigger to the tooltip content

### Requirement: Avatar Atom (REQ-04-07)

The system MUST provide an Avatar atom component that renders a user avatar image or initials fallback, supporting src, alt, name (for initials), size (sm/md/lg), and rounded (default).

#### Scenario: Render avatar with image

- GIVEN an Avatar with src="/user.jpg" and alt="John Doe"
- WHEN rendered
- THEN an <img> with src="/user.jpg" and alt="John Doe" is present

#### Scenario: Fallback to initials

- GIVEN an Avatar with name="John Doe" and no src
- WHEN rendered
- THEN "JD" initials appear in a colored circle

### Requirement: Divider Atom (REQ-04-08)

The system MUST provide a Divider atom component that renders an HR element with Tailwind styling, supporting orientation (horizontal/vertical) and spacing variants.

#### Scenario: Horizontal divider

- GIVEN a Divider with orientation="horizontal"
- WHEN rendered
- THEN an <hr> element with border-gray-200 and my-4 margin is present

#### Scenario: Vertical divider

- GIVEN a Divider with orientation="vertical"
- WHEN rendered
- THEN the divider renders as a vertical line with appropriate height

### Requirement: Datepicker Atom (REQ-04-09)

The system MUST provide a Datepicker atom component that renders a date input with a calendar dropdown, supporting value, onChange, min/max date constraints, placeholder, disabled, and locale (es-CL). The calendar SHALL be keyboard-navigable.

#### Scenario: Select date

- GIVEN a Datepicker with no value
- WHEN the user clicks the input and selects January 15, 2025
- THEN onChange is called with DateOnly or Date object representing 2025-01-15

#### Scenario: Min/max date constraints

- GIVEN a Datepicker with min={today} and max={today+30days}
- WHEN the user opens the calendar
- THEN dates before today and after today+30 days are visually disabled or non-selectable

#### Scenario: Keyboard navigation

- GIVEN a focused Datepicker input
- WHEN the user presses Arrow Down
- THEN the calendar dropdown opens
- AND arrow keys navigate between dates

### Requirement: FormField Molecule (REQ-04-10)

The system MUST provide a FormField molecule that composes Label + Input + error message, integrating with React Hook Form via register/control. It SHALL display validation errors inline and support all input types.

#### Scenario: Register with React Hook Form

- GIVEN a FormField with name="materia" inside a React Hook Form <FormProvider>
- WHEN the form is submitted with an empty required field
- THEN the validation error message appears below the input
- AND the input has aria-invalid="true"

#### Scenario: Display server-side error

- GIVEN a FormField that receives a server-side error for name="rut"
- WHEN rendered
- THEN the error message is displayed below the input with red text

### Requirement: SearchBar Molecule (REQ-04-11)

The system MUST provide a SearchBar molecule that renders a search input with an Icon, debounced onChange, clear button, and placeholder. It SHALL support ARIA search role.

#### Scenario: Debounced search input

- GIVEN a SearchBar with onSearch callback and debounceMs={300}
- WHEN the user types "expediente"
- THEN onSearch is called after 300ms of inactivity with value "expediente"

#### Scenario: Clear search

- GIVEN a SearchBar with value="test"
- WHEN the user clicks the clear (X) button
- THEN the input is cleared and onSearch is called with ""

### Requirement: FileUploader Molecule (REQ-04-12)

The system MUST provide a FileUploader molecule that renders a drag-and-drop file upload zone with file list, max size validation, accept types, and multiple file support. It SHALL integrate with React Hook Form.

#### Scenario: Upload single file

- GIVEN a FileUploader with accept=".pdf,.docx" and maxSize={10MB}
- WHEN a user drops a 5MB PDF file
- THEN the file appears in the file list with name and size
- AND onChange is called with the file

#### Scenario: Reject oversized file

- GIVEN a FileUploader with maxSize={10MB}
- WHEN a user drops a 15MB file
- THEN an error message "File exceeds maximum size of 10MB" is displayed
- AND the file is NOT added to the file list

#### Scenario: Drag and drop visual feedback

- GIVEN a FileUploader rendered on screen
- WHEN the user drags a file over the drop zone
- THEN the drop zone border changes to a highlighted state (e.g., border-blue-500 bg-blue-50)

### Requirement: Barrel Exports (REQ-04-13)

The system MUST provide index.ts barrel files for atoms and molecules directories that re-export all components.

#### Scenario: Import from barrel

- GIVEN atoms/index.ts and molecules/index.ts exist
- WHEN importing `import { Button, Label } from '@/components/atoms'`
- THEN the import resolves without errors
- AND `import { FormField, SearchBar } from '@/components/molecules'` also resolves

## Acceptance Criteria

- All 9 atoms render with correct default and variant styles (Tailwind classes)
- All 9 atoms support forwardRef
- All atoms support disabled state
- FormField integrates with React Hook Form (register + error display)
- SearchBar debounces input and clears
- FileUploader validates max size and accept types
- Datepicker supports locale es-CL and keyboard navigation
- Barrel exports compile without circular dependency errors