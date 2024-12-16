function smoothScroll(elementId) {
    const element = document.getElementById(elementId);
    if (element) {
        // Add offset for header height
        const headerOffset = 65;
        const elementPosition = element.getBoundingClientRect().top;
        const offsetPosition = elementPosition + window.pageYOffset - headerOffset;

        window.scrollTo({
            top: offsetPosition,
            behavior: 'smooth'
        });
    }
}

function observeNavigation(dotnetHelper, navElement, infoElement) {
    const observer = new IntersectionObserver(
        (entries) => {
            entries.forEach((entry) => {
                dotnetHelper.invokeMethodAsync('UpdateNavVisibility', !entry.isIntersecting);
            });
        },
        { threshold: 0, rootMargin: "-64px 0px 0px 0px" }
    );

    observer.observe(infoElement);

    const categoryObserver = new IntersectionObserver(
        (entries) => {
            entries.forEach((entry) => {
                if (entry.isIntersecting) {
                    const categoryId = entry.target.id;
                    dotnetHelper.invokeMethodAsync('UpdateCurrentCategory', categoryId);
                    // Llamada para asegurar la visibilidad de la categoría en el menú
                    scrollActiveCategoryIntoView(navElement, document.getElementById(categoryId));
                }
            });
        },
        // Ajustes para mejorar la precisión en la detección de secciones
        { threshold: 0.5, rootMargin: "-70px 0px -30% 0px" }
    );

    // Observa cada sección de categoría
    document.querySelectorAll('.category-section').forEach((section) => {
        categoryObserver.observe(section);
    });
}

function scrollActiveCategoryIntoView(navRef, activeElementRef) {
    const navElement = navRef;
    const activeElement = activeElementRef;

    if (navElement && activeElement) {
        const navRect = navElement.getBoundingClientRect();
        const activeRect = activeElement.getBoundingClientRect();

        if (navElement.scrollWidth > navElement.clientWidth) {
            // Ensure the active element is positioned at the start
            navElement.scrollTo({
                left: activeElement.offsetLeft,
                behavior: 'smooth'
            });
        }
    }
}