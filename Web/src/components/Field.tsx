import { useId, type InputHTMLAttributes, type ReactNode, type SelectHTMLAttributes, type TextareaHTMLAttributes } from 'react';

interface FieldProps {
  label: string;
  hint?: string;
  /** Filtra una lista: no pertenece a un formulario, así que no es ni obligatorio ni opcional. */
  isFilter?: boolean;
}

function Field({ label, hint, isFilter = false, required, className = '', render }: FieldProps & {
  required?: boolean;
  className?: string;
  render: (ids: { id: string; 'aria-describedby'?: string }) => ReactNode;
}) {
  const id = useId();
  const hintId = `${id}-ayuda`;
  return (
    <div className={className}>
      <label htmlFor={id} className="mb-1 block font-medium">
        {label}
        {!required && !isFilter && <span className="font-normal text-steel"> (opcional)</span>}
      </label>
      {render({ id, 'aria-describedby': hint ? hintId : undefined })}
      {hint && <p id={hintId} className="mt-1 text-sm text-steel">{hint}</p>}
    </div>
  );
}

export function TextField({ label, hint, isFilter = false, className, required = !isFilter, ...props }: FieldProps & InputHTMLAttributes<HTMLInputElement>) {
  return (
    <Field label={label} hint={hint} isFilter={isFilter} required={required} className={className}
      render={(ids) => <input className="control" required={required} {...ids} {...props} />} />
  );
}

export function TextArea({ label, hint, isFilter = false, className, required = !isFilter, ...props }: FieldProps & TextareaHTMLAttributes<HTMLTextAreaElement>) {
  return (
    <Field label={label} hint={hint} isFilter={isFilter} required={required} className={className}
      render={(ids) => <textarea className="control" rows={3} required={required} {...ids} {...props} />} />
  );
}

export function SelectField({ label, hint, isFilter = false, className, required = !isFilter, children, ...props }: FieldProps & SelectHTMLAttributes<HTMLSelectElement>) {
  return (
    <Field label={label} hint={hint} isFilter={isFilter} required={required} className={className}
      render={(ids) => <select className="control" required={required} {...ids} {...props}>{children}</select>} />
  );
}

export function SearchField({ label, value, onSearch, placeholder }: {
  label: string;
  value: string;
  onSearch: (value: string) => void;
  placeholder: string;
}) {
  return (
    <input type="search" aria-label={label} placeholder={placeholder} value={value}
      onChange={(event) => onSearch(event.target.value)} className="control sm:max-w-80" />
  );
}
