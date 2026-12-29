import { GoogleOAuthProvider, useGoogleLogin } from '@react-oauth/google';
import { useApi } from '../lib/useApi';
import { Button } from './Button';

interface Props {
  onToken: (accessToken: string) => void;
  onError: (message: string) => void;
}

/** Solo aparece si el servidor tiene configurado el acceso con Google. */
export function GoogleButton(props: Props) {
  const { data } = useApi<{ clientId: string | null }>('auth/google');
  if (!data?.clientId) return null;
  return (
    <GoogleOAuthProvider clientId={data.clientId}>
      <SignInButton {...props} />
    </GoogleOAuthProvider>
  );
}

function SignInButton({ onToken, onError }: Props) {
  const signIn = useGoogleLogin({
    onSuccess: ({ access_token }) => onToken(access_token),
    onError: () => onError('Google no confirmó tu cuenta. Inténtalo de nuevo.'),
    onNonOAuthError: ({ type }) => {
      if (type === 'popup_failed_to_open') onError('El navegador bloqueó la ventana de Google. Permite las ventanas emergentes.');
    },
  });
  return <Button variant="secondary" className="w-full" onClick={() => signIn()}>Entrar con Google</Button>;
}
