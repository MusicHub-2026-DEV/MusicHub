// Follow / Following toggle (becomes a POST to the server in MVC)
const followButton = document.querySelector('.btn-follow');

followButton.addEventListener('click', () => {
    const following = followButton.getAttribute('aria-pressed') !== 'true';

    followButton.setAttribute('aria-pressed', following);
    followButton.querySelector('span').textContent = following ? 'Seguindo' : 'Seguir';
    followButton.querySelector('i').className = following ? 'fa-solid fa-check' : 'fa-solid fa-plus';
});

// same effect as the home page: sections fade up when they enter the viewport
const observer = new IntersectionObserver(entries => {
    entries.forEach(entry => {
        if (entry.isIntersecting) {
            entry.target.classList.add('visivel');
            observer.unobserve(entry.target);
        }
    });
}, { threshold: 0.1 });

document.querySelectorAll('.revelar').forEach(section => observer.observe(section));
