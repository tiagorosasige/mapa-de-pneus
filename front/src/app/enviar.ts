/** POST em JSON. Leva o token antifalsificação quando a página trouxe um (fora do modo de exemplo). */
export function enviar(endereco: string, corpo: unknown): Promise<Response> {
  const token = document.querySelector<HTMLInputElement>('input[name="__RequestVerificationToken"]')?.value;
  return fetch(endereco, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json', ...(token ? { RequestVerificationToken: token } : {}) },
    body: JSON.stringify(corpo),
  });
}
