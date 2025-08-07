const amountButtons = document.querySelectorAll('.amount-btn');
const amountInput = document.getElementById('monto');

amountButtons.forEach(button => {
    button.addEventListener('click', () => {
        
        const rawAmount = button.textContent.replace(/[^\d]/g, '');
        amountInput.value = parseFloat(rawAmount).toFixed(2); 
    });
});
