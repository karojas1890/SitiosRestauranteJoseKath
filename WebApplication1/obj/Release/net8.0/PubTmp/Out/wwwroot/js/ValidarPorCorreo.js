// Variables globales
let resendTimer = 0;
let resendInterval;

// Inicializar cuando la página cargue
document.addEventListener('DOMContentLoaded', function () {
    const form = document.getElementById('verificationForm');
    const codeInput = document.getElementById('Codigo');
   
 
    codeInput.addEventListener('input', function () {
        const value = this.value.replace(/\D/g, ''); // Solo números
        this.value = value;

        // Limpia  mensajes
        hideMessages();
        codeInput.classList.remove('error');

    });

});

// Función para validar el código
function validateCode(code) {
    return /^\d{6}$/.test(code);
}




// Actualizar texto del boton de reenvio
function updateResendButton() {
    const resendBtn = document.getElementById('resendBtn');
    const span = resendBtn.querySelector('span:last-child');

    if (resendTimer > 0) {
        span.textContent = `Reenviar código (${resendTimer}s)`;
    } else {
        span.textContent = 'Reenviar código';
    }
}

// Mostrar mensaje de error
function showErrorMessage(message = 'Código inválido. Debe contener 6 dígitos.') {
    const errorMessage = document.getElementById('errorMessage');
    const codeInput = document.getElementById('Codigo');

    errorMessage.textContent = message;
    errorMessage.style.display = 'block';
    codeInput.classList.add('error');
    hideSuccessMessage();
}



// Ocultar mensajes
function hideMessages() {
    hideErrorMessage();
    hideSuccessMessage();
}

function hideErrorMessage() {
    document.getElementById('errorMessage').style.display = 'none';
}

function hideSuccessMessage() {
    document.getElementById('successMessage').style.display = 'none';
}

// Auto-focus en el input al cargar
window.addEventListener('load', function () {
    document.getElementById('Codigo').focus();
});