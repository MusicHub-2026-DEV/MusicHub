const slides = document.querySelectorAll('.slide');

if (slides.length > 0) {
    const dots = document.querySelector('.pontos');
    let currentSlide = 0;
    let timer = null;

    slides.forEach((_, i) => {
        const dot = document.createElement('button');
        dot.className = 'ponto';
        dot.setAttribute('aria-label', `Slide ${i + 1}`);
        dot.addEventListener('click', () => goTo(i));
        dots.appendChild(dot);
    });

    function goTo(index) {
        currentSlide = (index + slides.length) % slides.length;

        slides.forEach((slide, i) => slide.classList.toggle('ativo', i === currentSlide));
        dots.querySelectorAll('.ponto').forEach((dot, i) => dot.classList.toggle('ativo', i === currentSlide));

        clearInterval(timer);
        timer = setInterval(() => goTo(currentSlide + 1), 8000);
    }

    document.getElementById('btn-proximo').addEventListener('click', () => goTo(currentSlide + 1));
    document.getElementById('btn-anterior').addEventListener('click', () => goTo(currentSlide - 1));

    goTo(0);
}

document.querySelector('.hero-busca').addEventListener('submit', event => event.preventDefault());
