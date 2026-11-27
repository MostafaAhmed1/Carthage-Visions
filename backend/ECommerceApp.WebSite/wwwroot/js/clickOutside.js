let clickOutsideHandler = null;
let dotNetRef = null;
let targetElement = null;

export function addClickOutsideListener(element, dotNetReference) {
    targetElement = element;
    dotNetRef = dotNetReference;
    
    // Remove existing listener if any
    removeClickOutsideListener();
    
    clickOutsideHandler = function(event) {
        if (targetElement && !targetElement.contains(event.target)) {
            // Check if the clicked element is not the hamburger button
            const hamburgerButton = document.querySelector('[aria-label="القائمة"]');
            if (hamburgerButton && !hamburgerButton.contains(event.target)) {
                dotNetRef.invokeMethodAsync('CloseMenuFromJS');
            }
        }
    };
    
    // Add a small delay to prevent immediate closing
    setTimeout(() => {
        document.addEventListener('click', clickOutsideHandler);
    }, 100);
}

export function removeClickOutsideListener() {
    if (clickOutsideHandler) {
        document.removeEventListener('click', clickOutsideHandler);
        clickOutsideHandler = null;
    }
}