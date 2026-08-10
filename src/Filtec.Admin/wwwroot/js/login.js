// Submits login credentials to the /Account/login endpoint via fetch, so the auth cookie is written
// on the response (this cannot happen inside the Blazor SignalR circuit).
// Returns true on success (200), false on invalid credentials (401). The caller reloads on true.
window.filtecLogin = async function (userName, password) {
    const token = await antiforgeryToken();
    if (!token) return false;

    const body = new URLSearchParams();
    body.append('userName', userName ?? '');
    body.append('password', password ?? '');
    body.append('__RequestVerificationToken', token);

    const response = await fetch('/Account/login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
        credentials: 'same-origin',
        body: body.toString()
    });

    return response.ok;
};

// The page renders with prerender:false, so a signed-out visitor has no token in the DOM to reuse —
// /Account/antiforgery issues the cookie and hands back its matching request token. An existing input
// is preferred when present (a signed-in user re-authenticating) so we do not rotate a token the
// logout form is still holding.
async function antiforgeryToken() {
    const input = document.querySelector('input[name="__RequestVerificationToken"]');
    if (input?.value) return input.value;

    try {
        const response = await fetch('/Account/antiforgery', { credentials: 'same-origin' });
        if (!response.ok) return null;
        return (await response.json()).token;
    } catch {
        return null;
    }
}
