(() => {
    const form = document.getElementById("vault-login-form");
    if (!form) return;

    const submitBtn = document.getElementById("vault-login-submit");
    const spinner = document.getElementById("vault-login-spinner");

    const setLoading = (isLoading) => {
        if (!submitBtn) return;
        submitBtn.disabled = isLoading;
        if (spinner) {
            spinner.classList.toggle("d-none", !isLoading);
        }
    };

    form.addEventListener("submit", () => {
        const hasJQueryValidation =
            typeof window.$ !== "undefined" &&
            typeof window.$.validator !== "undefined";

        if (hasJQueryValidation && !window.$(form).valid()) {
            setLoading(false);
            return;
        }

        setLoading(true);
        // fallback para evitar estado travado caso algo bloqueie o submit
        window.setTimeout(() => setLoading(false), 8000);
    });

    const inputs = form.querySelectorAll(".form-control");
    inputs.forEach((input) => {
        input.addEventListener("focus", () => {
            const alerts = form.querySelectorAll(".alert");
            alerts.forEach((alert) => alert.classList.add("d-none"));
        });
    });
})();

