(() => {
    const sideMenu = document.getElementById("side-menu");
    const toggleBtn = document.getElementById("menu-toggle");
    const closeBtn = document.getElementById("menu-close");
    const body = document.body;

    if (!sideMenu || !toggleBtn) return;

    const toggle = () => body.classList.toggle("menu-open");

    toggleBtn.addEventListener("click", toggle);
    if (closeBtn) closeBtn.addEventListener("click", () => body.classList.remove("menu-open"));

    // Fechar menu ao clicar fora (mobile/desktop)
    document.addEventListener("click", (e) => {
        if (!body.classList.contains("menu-open")) return;
        const isClickInside = sideMenu.contains(e.target) || toggleBtn.contains(e.target);
        if (!isClickInside) body.classList.remove("menu-open");
    });

    // Submenu simples
    document.querySelectorAll(".submenu-toggle").forEach((btn) => {
        const target = document.querySelector(btn.dataset.target);
        if (!target) return;
        btn.addEventListener("click", () => {
            const isOpen = target.classList.toggle("open");
            btn.classList.toggle("active", isOpen);
        });
    });
})();

