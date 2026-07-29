// Submits login credentials to the /Account/login controller action via fetch, so the auth
// cookie is written on the response (this cannot happen inside the Blazor SignalR circuit).
// Returns true on success (200), false on invalid credentials (401). The caller reloads on true.
window.filtecLogin = async function (userName, password) {
    const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
    const body = new URLSearchParams();
    body.append('userName', userName ?? '');
    body.append('password', password ?? '');
    if (tokenInput) body.append('__RequestVerificationToken', tokenInput.value);

    const response = await fetch('/Account/login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
        credentials: 'same-origin',
        body: body.toString()
    });

    return response.ok;
};
