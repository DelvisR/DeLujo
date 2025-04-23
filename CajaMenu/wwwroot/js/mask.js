
function applyCardMask(inputId) {
    const input = document.getElementById(inputId);

    // Verificar si el elemento existe
    if (!input) {
        console.warn("No se encontró el elemento de entrada para aplicar la máscara.");
        return;
    }


    // Eliminar todos los caracteres no numéricos
    let numericValue = input.value.replace(/\D/g, '');

    // Aplicar la máscara "0000-0000-0000-0000" solo si no se está eliminando un carácter
    if (numericValue.length > 0) {
        if (numericValue.length <= 4) {
            input.value = numericValue; // Sin guion si tiene menos de 4 dígitos
        } else if (numericValue.length <= 8) {
            input.value = `${numericValue.substring(0, 4)}-${numericValue.substring(4)}`;
        } else if (numericValue.length <= 12) {
            input.value =
                `${numericValue.substring(0, 4)}-${numericValue.substring(4, 8)}-${numericValue.substring(8)}`;
        } else {
            input.value =
                `${numericValue.substring(0, 4)}-${numericValue.substring(4, 8)}-${numericValue.substring(8, 12)}-${
                numericValue.substring(12, 16)}`;
        }
    } else {
        input.value = "";
    }

    // Limitar la longitud máxima del campo
    if (numericValue.length > 16) {
        input.value = input.value.slice(0, 19); // Máximo 16 dígitos + 3 guiones
    }

}

function numericOnlyText(inputId) {
    const input = document.getElementById(inputId);

    // Verificar si el elemento existe
    if (!input) {
        console.warn("No se encontró el elemento de entrada para validar números.");
        return;
    }

    // Eliminar todos los caracteres no numéricos
    let numericValue = input.value.replace(/\D/g, '');
    input.value = numericValue;
}