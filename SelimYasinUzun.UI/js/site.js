(function () {
    const canvas = document.getElementById("bgNetworkCanvas");
    if (!canvas) return;
    const ctx = canvas.getContext("2d");
    if (!ctx) return;

    let width = 0;
    let height = 0;
    let dpr = Math.min(window.devicePixelRatio || 1, 2);
    const nodes = [];
    const mouse = { x: null, y: null, radius: 185 };

    function resize() {
        width = window.innerWidth;
        height = window.innerHeight;
        canvas.width = Math.floor(width * dpr);
        canvas.height = Math.floor(height * dpr);
        canvas.style.width = width + "px";
        canvas.style.height = height + "px";
        ctx.setTransform(dpr, 0, 0, dpr, 0, 0);

        const targetCount = Math.max(36, Math.min(72, Math.floor((width * height) / 22000)));
        if (nodes.length === 0) {
            for (let i = 0; i < targetCount; i++) {
                nodes.push({
                    x: Math.random() * width,
                    y: Math.random() * height,
                    vx: (Math.random() - 0.5) * 0.45,
                    vy: (Math.random() - 0.5) * 0.45,
                    r: Math.random() * 1.9 + 1.4,
                    hue: i % 3 === 0 ? "56, 189, 248" : "37, 99, 235"
                });
            }
        }
    }

    function drawFrame() {
        ctx.clearRect(0, 0, width, height);

        for (let i = 0; i < nodes.length; i++) {
            const n = nodes[i];
            n.x += n.vx;
            n.y += n.vy;

            if (n.x < 0 || n.x > width) n.vx *= -1;
            if (n.y < 0 || n.y > height) n.vy *= -1;

            if (mouse.x !== null && mouse.y !== null) {
                const dx = mouse.x - n.x;
                const dy = mouse.y - n.y;
                const dist = Math.hypot(dx, dy);
                if (dist > 8 && dist < mouse.radius) {
                    const pull = (1 - dist / mouse.radius) * 0.015;
                    n.x += dx * pull;
                    n.y += dy * pull;
                }
            }

            // Connect nearby nodes
            for (let j = i + 1; j < nodes.length; j++) {
                const m = nodes[j];
                const dist = Math.hypot(n.x - m.x, n.y - m.y);
                if (dist < 155) {
                    const alpha = (1 - dist / 155) * 0.22;
                    ctx.strokeStyle = `rgba(37, 99, 235, ${alpha.toFixed(3)})`;
                    ctx.lineWidth = 1;
                    ctx.beginPath();
                    ctx.moveTo(n.x, n.y);
                    ctx.lineTo(m.x, m.y);
                    ctx.stroke();
                }
            }

            // Connect to cursor
            if (mouse.x !== null && mouse.y !== null) {
                const md = Math.hypot(n.x - mouse.x, n.y - mouse.y);
                if (md < mouse.radius) {
                    const alpha = (1 - md / mouse.radius) * 0.42;
                    ctx.strokeStyle = `rgba(14, 165, 233, ${alpha.toFixed(3)})`;
                    ctx.lineWidth = 1.25;
                    ctx.beginPath();
                    ctx.moveTo(n.x, n.y);
                    ctx.lineTo(mouse.x, mouse.y);
                    ctx.stroke();
                }
            }

            // Draw node
            ctx.fillStyle = `rgba(${n.hue}, 0.55)`;
            ctx.beginPath();
            ctx.arc(n.x, n.y, n.r, 0, Math.PI * 2);
            ctx.fill();
        }
    }

    function animate() {
        drawFrame();
        window.requestAnimationFrame(animate);
    }

    window.addEventListener("resize", resize, { passive: true });
    window.addEventListener("mousemove", function (e) {
        mouse.x = e.clientX;
        mouse.y = e.clientY;
    }, { passive: true });
    window.addEventListener("mouseleave", function () {
        mouse.x = null;
        mouse.y = null;
    });

    resize();
    drawFrame();
    animate();
})();
