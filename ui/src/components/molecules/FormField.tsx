import { ReactElement, ReactNode, cloneElement, isValidElement, useId } from 'react';
import Label from '../atoms/Label';

interface FormFieldProps {
  label?: string;
  required?: boolean;
  error?: string;
  children: ReactNode;
  className?: string;
}

export default function FormField({ label, required, error, children, className = '' }: FormFieldProps) {
  const generatedId = useId();
  const child = isValidElement(children) ? (children as ReactElement<{ id?: string }>) : null;
  const controlId = child?.props.id ?? generatedId;
  const control = child ? cloneElement(child, { id: controlId }) : children;

  return (
    <div className={className}>
      {label && <Label htmlFor={controlId} required={required}>{label}</Label>}
      {control}
      {error && <p className="mt-1 text-xs text-primary-700">{error}</p>}
    </div>
  );
}
