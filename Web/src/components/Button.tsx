import type { ButtonHTMLAttributes } from 'react';
import { Link, type LinkProps } from 'react-router-dom';

type Variant = 'primary' | 'secondary' | 'danger' | 'quiet';

const base =
  'inline-flex min-h-10 items-center justify-center gap-2 rounded-control px-4 py-2 font-medium transition-colors disabled:opacity-55';

const variants: Record<Variant, string> = {
  primary: 'bg-action text-white enabled:hover:bg-action-dark',
  secondary: 'border border-[#8b96a3] bg-paper text-ink enabled:hover:bg-floor',
  danger: 'border border-stop bg-paper text-stop enabled:hover:bg-stop-soft',
  quiet: 'text-action underline-offset-4 enabled:hover:underline',
};

interface ButtonProps extends ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: Variant;
  /** Mientras dura la acción se bloquea y muestra este texto. */
  busy?: boolean;
  busyText?: string;
}

export function Button({ variant = 'primary', busy = false, busyText, className = '', type = 'button', disabled, children, ...props }: ButtonProps) {
  return (
    <button type={type} disabled={disabled || busy} aria-busy={busy} className={`${base} ${variants[variant]} ${className}`} {...props}>
      {busy && busyText ? busyText : children}
    </button>
  );
}

export function ButtonLink({ variant = 'primary', className = '', ...props }: LinkProps & { variant?: Variant }) {
  const hover = variants[variant].replaceAll('enabled:', '');
  return <Link className={`${base} ${hover} ${className}`} {...props} />;
}
