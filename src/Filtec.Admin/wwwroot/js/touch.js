// iPhone and iPad send no click for a tap unless an element under <body> has its own handler; Blazor only listens on the document.
document.addEventListener('touchstart', (e) => {
    let top = e.target;
    while (top.parentElement && top.parentElement !== document.body) top = top.parentElement;
    top.onclick ??= () => {};
}, { capture: true, passive: true });
