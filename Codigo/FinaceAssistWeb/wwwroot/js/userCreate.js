(() => {
    const form = document.getElementById("vault-form");
    if (!form) return;

    const submitBtn = document.getElementById("vault-submit");
    const spinner = document.getElementById("vault-submit-spinner");

    const setLoading = (isLoading) => {
        if (!submitBtn) return;
        submitBtn.disabled = isLoading;
        if (spinner) {
            spinner.classList.toggle("d-none", !isLoading);
        }
    };

    form.addEventListener("submit", (event) => {
        if (!submitBtn) return;

        const hasJQueryValidation =
            typeof window.$ !== "undefined" &&
            typeof window.$.validator !== "undefined";

        if (hasJQueryValidation && !window.$(form).valid()) {
            setLoading(false);
            return;
        }

        setLoading(true);

        // Fallback: reabilita caso a submissão seja bloqueada no cliente.
        window.setTimeout(() => setLoading(false), 8000);
    });

    // Limpa alertas ao focar nos campos para reduzir ruído visual.
    const inputs = form.querySelectorAll(".form-control");
    inputs.forEach((input) => {
        input.addEventListener("focus", () => {
            const alerts = form.querySelectorAll(".alert");
            alerts.forEach((alert) => alert.classList.add("d-none"));
        });
    });
})();
