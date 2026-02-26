// ================== BANNER SLIDER (TRÊN CÙNG) ==================
(function () {
    const track = document.getElementById("banner-track");
    if (!track) return;

    const slides = track.children;
    const total = slides.length;
    let index = 0;

    const prevBtn = document.getElementById("banner-prev");
    const nextBtn = document.getElementById("banner-next");
    const dots = document.querySelectorAll(".banner-dot");

    function goTo(i) {
        index = (i + total) % total;
        track.style.transform = "translateX(" + (-index * 100) + "%)";
        dots.forEach((d, k) => d.classList.toggle("active", k === index));
    }

    if (prevBtn) prevBtn.onclick = () => goTo(index - 1);
    if (nextBtn) nextBtn.onclick = () => goTo(index + 1);
    dots.forEach(d => d.onclick = () => goTo(parseInt(d.dataset.index)));

    // Auto slide
    setInterval(() => goTo(index + 1), 5000);
})();


// ================== CAROUSEL SẢN PHẨM (NEWEST / BEST / MEDICAL) ==================
(function () {
    // Định nghĩa từng carousel một cách rõ ràng
    const carousels = [
        {
            trackSelector: '#newest-track',
            prevSelector: '#newest-products .btn-left',
            nextSelector: '#newest-products .btn-right'
        },
        {
            trackSelector: '#best-track',
            prevSelector: '#best-selling-products .btn-left',
            nextSelector: '#best-selling-products .btn-right'
        },
        {
            trackSelector: '#medical-track',           // 👈 Thiết bị y tế
            prevSelector: '#medical-products .btn-left',
            nextSelector: '#medical-products .btn-right'
        }
    ];

    carousels.forEach(cfg => {
        const track = document.querySelector(cfg.trackSelector);
        const btnPrev = document.querySelector(cfg.prevSelector);
        const btnNext = document.querySelector(cfg.nextSelector);

        if (!track || !btnPrev || !btnNext) return;   // không đủ element thì bỏ qua

        function step() {
            const card = track.querySelector('.product-card');
            const gap = parseInt(getComputedStyle(track).gap || '16', 10);
            return card ? card.getBoundingClientRect().width + gap : 300;
        }

        function updateButtons() {
            const atStart = track.scrollLeft <= 0;
            const atEnd = Math.ceil(track.scrollLeft + track.clientWidth) >= track.scrollWidth;
            btnPrev.disabled = atStart;
            btnNext.disabled = atEnd;
        }

        // Click nút trái/phải
        btnPrev.addEventListener('click', () =>
            track.scrollBy({ left: -step(), behavior: 'smooth' })
        );
        btnNext.addEventListener('click', () =>
            track.scrollBy({ left: step(), behavior: 'smooth' })
        );

        // Cập nhật trạng thái nút
        track.addEventListener('scroll', updateButtons);
        window.addEventListener('resize', updateButtons);
        updateButtons();

        // Kéo giữ chuột để drag-to-scroll
        let isDown = false, startX = 0, scrollStart = 0;

        track.addEventListener('mousedown', e => {
            isDown = true;
            startX = e.pageX;
            scrollStart = track.scrollLeft;
            track.classList.add('dragging');
        });

        window.addEventListener('mouseup', () => {
            isDown = false;
            track.classList.remove('dragging');
        });

        window.addEventListener('mousemove', e => {
            if (!isDown) return;
            const dx = e.pageX - startX;
            track.scrollLeft = scrollStart - dx;
        });
    });
})();
