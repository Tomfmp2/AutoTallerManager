import { readForm } from '../lib/form';
import { useAction } from '../lib/useAction';
import { FormDialog } from './Dialog';
import { TextArea } from './Field';

/** Pide el motivo de una decisión que la otra persona va a leer. */
export function ReasonDialog({ title, hint, submitText, done, onReason, onClose }: {
  title: string;
  hint: string;
  submitText: string;
  done: string;
  onReason: (reason: string) => Promise<void>;
  onClose: () => void;
}) {
  const { run, busy, error } = useAction();
  return (
    <FormDialog title={title} submitText={submitText} busy={busy} error={error} danger onClose={onClose}
      onSubmit={async (event) => {
        const reason = readForm(event).text('reason');
        if (await run(() => onReason(reason), done)) onClose();
      }}>
      <TextArea label="Motivo" name="reason" hint={hint} maxLength={500} />
    </FormDialog>
  );
}

export function ConfirmDialog({ title, text, submitText, done, onConfirm, onClose }: {
  title: string;
  text: string;
  submitText: string;
  done: string;
  onConfirm: () => Promise<void>;
  onClose: () => void;
}) {
  const { run, busy, error } = useAction();
  return (
    <FormDialog title={title} submitText={submitText} busy={busy} error={error} danger onClose={onClose}
      onSubmit={async (event) => {
        event.preventDefault();
        if (await run(onConfirm, done)) onClose();
      }}>
      <p>{text}</p>
    </FormDialog>
  );
}
