function createFlyingElement(sourceElement, targetElement, imageUrl) {
    const sourceRect = sourceElement.getBoundingClientRect();
    const targetRect = targetElement.getBoundingClientRect();
    const flyingElement = document.createElement('div');
    const fallbackIcon = `
    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="currentColor">
      <path d="M7 18c-1.1 0-1.99.9-1.99 2S5.9 22 7 22s2-.9 2-2-.9-2-2-2zM1 2v2h2l3.6 7.59-1.35 2.45c-.16.28-.25.61-.25.96 0 1.1.9 2 2 2h12v-2H7.42c-.14 0-.25-.11-.25-.25l.03-.12.9-1.63h7.45c.75 0 1.41-.41 1.75-1.03l3.58-6.49c.08-.14.12-.31.12-.48 0-.55-.45-1-1-1H5.21l-.94-2H1zm16 16c-1.1 0-1.99.9-1.99 2s.89 2 1.99 2 2-.9 2-2-.9-2-2-2z"/>
    </svg>`;
    flyingElement.style.cssText = `
    position: fixed;
    z-index: 9999;
    width: 50px;
    height: 50px;
    border-radius: 50%;
    pointer-events: none;
    transition: all 0.9s cubic-bezier(0.25, 0.1, 0.25, 1); /* !!! Reduce la duración de la transición */
    opacity: 0.9;
    left: ${sourceRect.left + sourceRect.width / 2 - 25}px;
    top: ${sourceRect.top + sourceRect.height / 2 - 25}px;
    background-color: var(--mud-palette-primary);
    display: flex;
    align-items: center;
    justify-content: center;
    color: white;
  `;
    flyingElement.innerHTML = fallbackIcon;

    const img = new Image();
    img.onload = () => {
        flyingElement.style.backgroundImage = `url('${imageUrl}')`;
        flyingElement.style.backgroundSize = 'cover';
        flyingElement.innerHTML = ''; // Removemos el SVG si la imagen carga
    };
    img.onerror = () => {
        console.log('Using fallback cart icon');
    };
    img.src = imageUrl;
    document.body.appendChild(flyingElement);

    setTimeout(() => {
        flyingElement.style.transform = 'scale(0.3) rotate(360deg)';
        flyingElement.style.opacity = '0.7';
        flyingElement.style.left = `${targetRect.left + targetRect.width / 2 - 15}px`;
        flyingElement.style.top = `${targetRect.top + targetRect.height / 2 - 15}px`;
    }, 100);

    setTimeout(() => {
        document.body.removeChild(flyingElement);
    }, 1000); // !!! Reduce el tiempo para remover el elemento
}

function bounceCartIcon(cartIcon) {
    cartIcon.style.transition = 'transform 0.3s cubic-bezier(0.68, -0.55, 0.265, 1.55)'; /* !!! Reduce la duración de la transición */
    cartIcon.style.transform = 'scale(1.5)';
    setTimeout(() => { cartIcon.style.transform = 'scale(1.2)'; }, 200);
    setTimeout(() => { cartIcon.style.transform = 'scale(1.3)'; }, 300);
    setTimeout(() => { cartIcon.style.transform = 'scale(1)'; }, 400);

}

function animateAddToCart(sourceElementId, cartIconId, imageUrl) {
    const sourceElement = document.getElementById(sourceElementId);
    const cartIcon = document.getElementById(cartIconId);
    if (sourceElement && cartIcon) {
        createFlyingElement(sourceElement, cartIcon, imageUrl);
        setTimeout(() => {
            bounceCartIcon(cartIcon);
        }, 800); /* !!! Reduce el retraso para el bounce */
    }
}
