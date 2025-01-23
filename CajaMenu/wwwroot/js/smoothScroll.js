function smoothScroll(elementId) {
    const element = document.getElementById(elementId);
    if (element) {
        // Add offset for header height
        /* const headerOffset = 65;*/
        const headerOffset = 98;
        const elementPosition = element.getBoundingClientRect().top;
        const offsetPosition = elementPosition + window.pageYOffset - headerOffset;

        window.scrollTo({
            top: offsetPosition,
            behavior: 'smooth'
        });
    }
}

//function observeNavigation(dotnetHelper, navElement, infoElement) {
//    const observer = new IntersectionObserver(
//        (entries) => {
//            entries.forEach((entry) => {
//                dotnetHelper.invokeMethodAsync('UpdateNavVisibility', !entry.isIntersecting);
//            });
//        },
//        { threshold: 0, rootMargin: "-64px 0px 0px 0px" }
//    );

//    observer.observe(infoElement);

//    const categoryObserver = new IntersectionObserver(
//        (entries) => {
//            entries.forEach((entry) => {
//                if (entry.isIntersecting) {
//                    const categoryId = entry.target.id;
//                    dotnetHelper.invokeMethodAsync('UpdateCurrentCategory', categoryId);
//                    // Llamada para asegurar la visibilidad de la categoría en el menú
//                    scrollActiveCategoryIntoView(navElement, document.getElementById(categoryId));
//                }
//            });
//        },
//        // Ajustes para mejorar la precisión en la detección de secciones
//        { threshold: 0.1, rootMargin: "-65px 0px -30% 0px" }
//    );

//    // Observa cada sección de categoría
//    document.querySelectorAll('.category-section').forEach((section) => {
//        categoryObserver.observe(section);
//    });
//}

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
                   
                }
            });
        },
        // Ajustes para mejorar la precisión en la detección de secciones
        { threshold: 0, rootMargin: "-64px 0px -30% 0px" }
    );

    // Observa cada sección de categoría
    document.querySelectorAll('.category-section').forEach((section) => {
        categoryObserver.observe(section);
    });
}

//function scrollActiveCategoryIntoView(navRef, activeElementRef) {
//    const navElement = navRef;
//    const activeElement = activeElementRef;

//    if (navElement && activeElement) {
//        const navRect = navElement.getBoundingClientRect();
//        const activeRect = activeElement.getBoundingClientRect();

//        if (navElement.scrollWidth > navElement.clientWidth) {
//            // Ensure the active element is positioned at the start
//            navElement.scrollTo({
//                left: activeRect.offsetLeft,
//                behavior: 'smooth'
//            });
//        }
//    }
//}

function scrollActiveCategoryIntoView(navRef, activeElementRef) {
    const navElement = navRef;
    const activeElement = activeElementRef;

    if (navElement && activeElement) {
        const navRect = navElement.getBoundingClientRect();
        const activeRect = activeElement.getBoundingClientRect();

        if (navElement.scrollWidth > navElement.clientWidth) {
            // Calcula la posición del elemento activo en relación con el contenedor
            const activeLeft = activeElement.offsetLeft;

            // Calcula la posición objetivo para que el elemento activo quede en el centro
            const targetLeft = (navElement.clientWidth / 2) - (activeElement.offsetWidth / 2);

            // Ajusta la posición de desplazamiento para que el elemento activo quede en el centro
            const scrollLeft = activeLeft - targetLeft;

            // Asegúrate de que el scroll no sea menor que 0 y no exceda el ancho del contenedor
            const maxScrollLeft = navElement.scrollWidth - navElement.clientWidth;
            const finalScrollLeft = Math.min(Math.max(scrollLeft, 0), maxScrollLeft);

            // Aplica el desplazamiento suave
            navElement.scrollTo({
                left: finalScrollLeft,
                behavior: 'smooth'
            });
        }
    } else {
        navElement.scrollTo({
            left: navElement.scrollWidth,
            behavior: 'smooth'
        });
    }
}


window.lazyLoadImages = (imageClass) => {
    const images = document.querySelectorAll(imageClass);

    const observer = new IntersectionObserver((entries, observer) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                const img = entry.target;
                const cajaId = img.getAttribute('data-caja-id');
                const productId = img.getAttribute('data-product-id');

                // Llama al endpoint para obtener la URL de la imagen
                fetch(`/api/Product/GetImageUrl/${cajaId}/${productId}`)
                    .then(response => response.json())
                    .then(data => {
                        img.src = data.imageUrl;
                        observer.unobserve(img);
                    })
                    .catch(error => console.error('Error al cargar la imagen:', error));
            }
        });
    });

    images.forEach(image => {
        observer.observe(image);
    });
}


