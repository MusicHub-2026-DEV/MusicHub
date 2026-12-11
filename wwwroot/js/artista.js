const followButton = document.querySelector('.btn-follow');

followButton.addEventListener('click', () => {
    const following = followButton.getAttribute('aria-pressed') !== 'true';

    followButton.setAttribute('aria-pressed', following);
    followButton.querySelector('span').textContent = following ? 'Seguindo' : 'Seguir';
    followButton.querySelector('i').className = following ? 'fa-solid fa-check' : 'fa-solid fa-plus';
});
