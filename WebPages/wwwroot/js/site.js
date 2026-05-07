document.addEventListener('DOMContentLoaded', () => {
    document.querySelectorAll('.validation').forEach(item => {
        if (!item.textContent.trim()) item.style.display = 'none';
    });
});
