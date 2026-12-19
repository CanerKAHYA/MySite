(() => {
    "use strict";

    // 1. Live Radial Palette Switcher (Spencer Gabor FAB)
    const STORAGE_KEY = "mysite-theme";
    const applyTheme = (theme) => {
        document.documentElement.dataset.theme = theme;
        try { localStorage.setItem(STORAGE_KEY, theme); } catch {}
        document.querySelectorAll(".theme-swatch").forEach((btn) => {
            btn.classList.toggle("is-active", btn.dataset.setTheme === theme);
        });
    };

    const VALID_THEMES = new Set(["plum", "obsidian", "espresso", "midnight"]);
    const saved = (() => {
        try { return localStorage.getItem(STORAGE_KEY); } catch { return null; }
    })();
    applyTheme(saved && VALID_THEMES.has(saved) ? saved : "plum");

    const fabContainer = document.getElementById("themeFab");
    const fabToggle = document.getElementById("themeFabToggle");
    if (fabContainer && fabToggle) {
        fabToggle.addEventListener("click", (e) => {
            e.stopPropagation();
            const isOpen = fabContainer.classList.toggle("open");
            fabToggle.setAttribute("aria-expanded", String(isOpen));
        });

        document.querySelectorAll(".theme-swatch").forEach((swatch) => {
            swatch.addEventListener("click", (e) => {
                e.stopPropagation();
                applyTheme(swatch.dataset.setTheme);
                fabContainer.classList.remove("open");
                fabToggle.setAttribute("aria-expanded", "false");
            });
        });

        document.addEventListener("click", (e) => {
            if (!fabContainer.contains(e.target)) {
                fabContainer.classList.remove("open");
                fabToggle.setAttribute("aria-expanded", "false");
            }
        });
    }

    // 2. Top Scroll Progress Bar (Dion Pieters touch)
    const progressBar = document.getElementById("scrollProgress");
    if (progressBar) {
        const updateProgress = () => {
            const doc = document.documentElement;
            const scrollable = doc.scrollHeight - doc.clientHeight;
            const pct = scrollable > 0 ? Math.min(100, Math.max(0, (window.scrollY / scrollable) * 100)) : 0;
            progressBar.style.width = `${pct}%`;
        };
        window.addEventListener("scroll", updateProgress, { passive: true });
        updateProgress();
    }

    // 3. Mobile Floating Pill Drawer
    const mobileToggle = document.getElementById("mobileNavToggle");
    const mobileDrawer = document.getElementById("mobileNavDrawer");
    if (mobileToggle && mobileDrawer) {
        mobileToggle.addEventListener("click", (e) => {
            e.stopPropagation();
            const open = mobileDrawer.classList.toggle("open");
            mobileToggle.setAttribute("aria-expanded", String(open));
        });
        document.addEventListener("click", (e) => {
            if (!mobileDrawer.contains(e.target) && !mobileToggle.contains(e.target)) {
                mobileDrawer.classList.remove("open");
                mobileToggle.setAttribute("aria-expanded", "false");
            }
        });
    }

    // 3b. Spencer Gabor Hero Fan Card Spring-Physics Wave
    const heroDeck = document.querySelector(".hero-fan-deck");
    if (heroDeck) {
        const cards = Array.from(heroDeck.querySelectorAll(".hero-fan-card"));
        if (cards.length) {
            cards.forEach((c) => c.setAttribute("draggable", "false"));
            heroDeck.addEventListener("dragstart", (e) => e.preventDefault());

            // Gentle, plush spring-damper state per card
            const state = cards.map(() => ({ x: 0, y: 0, vx: 0, vy: 0, vRot: 0 }));
            const STIFFNESS = 0.042;
            const DAMPING = 0.88;
            let rafId = null;
            let pointerDown = false;
            let lastPx = null;
            let lastPy = null;
            let dragDist = 0;

            const stepPhysics = () => {
                let moving = false;
                for (let i = 0; i < cards.length; i++) {
                    const s = state[i];
                    // Soft Hooke's law spring pulling back to (0, 0)
                    s.vx = (s.vx - s.x * STIFFNESS) * DAMPING;
                    s.vy = (s.vy - s.y * STIFFNESS) * DAMPING;
                    s.x += s.vx;
                    s.y += s.vy;
                    // Smooth, gentle velocity-driven sway
                    s.vRot = s.vRot * 0.9 + s.vx * 0.45;

                    if (
                        Math.abs(s.x) > 0.05 ||
                        Math.abs(s.y) > 0.05 ||
                        Math.abs(s.vx) > 0.03 ||
                        Math.abs(s.vy) > 0.03 ||
                        Math.abs(s.vRot) > 0.03
                    ) {
                        moving = true;
                    } else {
                        s.x = s.y = s.vx = s.vy = s.vRot = 0;
                    }

                    cards[i].style.setProperty("--offsetX", s.x.toFixed(2));
                    cards[i].style.setProperty("--offsetY", s.y.toFixed(2));
                    cards[i].style.setProperty("--velocity", Math.max(-55, Math.min(55, s.vRot)).toFixed(2));
                }

                rafId = moving ? requestAnimationFrame(stepPhysics) : null;
            };

            const kickCard = (centerIdx, dx, dy) => {
                const boost = pointerDown ? 1.45 : 1.0;
                const clampedDx = Math.max(-36, Math.min(36, dx)) * boost;
                const clampedDy = Math.max(-36, Math.min(36, dy)) * boost;
                const falloff = [1.0, 0.42, 0.18, 0.07];

                for (let i = 0; i < cards.length; i++) {
                    const dist = Math.abs(i - centerIdx);
                    const weight = falloff[Math.min(dist, falloff.length - 1)];
                    state[i].vx += clampedDx * 0.22 * weight;
                    state[i].vy += clampedDy * 0.22 * weight;
                }

                if (!rafId) rafId = requestAnimationFrame(stepPhysics);
            };

            cards.forEach((card, idx) => {
                card.addEventListener("pointermove", (e) => {
                    if (lastPx === null || lastPy === null) {
                        lastPx = e.clientX;
                        lastPy = e.clientY;
                        return;
                    }
                    const dx = e.clientX - lastPx;
                    const dy = e.clientY - lastPy;
                    lastPx = e.clientX;
                    lastPy = e.clientY;
                    if (pointerDown) dragDist += Math.hypot(dx, dy);
                    if (Math.abs(dx) > 0.5 || Math.abs(dy) > 0.5) {
                        kickCard(idx, dx, dy);
                    }
                });

                card.addEventListener("pointerenter", (e) => {
                    lastPx = e.clientX;
                    lastPy = e.clientY;
                });

                card.addEventListener("click", (e) => {
                    if (dragDist > 18) {
                        e.preventDefault();
                        dragDist = 0;
                    }
                });
            });

            heroDeck.addEventListener("pointerdown", (e) => {
                pointerDown = true;
                dragDist = 0;
                lastPx = e.clientX;
                lastPy = e.clientY;
            });

            const clearDown = () => {
                pointerDown = false;
                lastPx = null;
                lastPy = null;
            };
            window.addEventListener("pointerup", clearDown);
            window.addEventListener("pointercancel", clearDown);
            heroDeck.addEventListener("pointerleave", () => {
                lastPx = null;
                lastPy = null;
            });
        }
    }

    // 4. Infinite Loop Curved Drag Carousel (Spencer Gabor Featured Work)
    const track = document.getElementById("featuredCarouselTrack");
    if (track) {
        const originalSlides = Array.from(track.querySelectorAll(".curved-slide"));
        const count = originalSlides.length;

        // Clone slides before and after for seamless infinite looping
        if (count >= 2) {
            const beforeFrag = document.createDocumentFragment();
            const afterFrag = document.createDocumentFragment();
            originalSlides.forEach((s) => {
                beforeFrag.appendChild(s.cloneNode(true));
                afterFrag.appendChild(s.cloneNode(true));
            });
            track.insertBefore(beforeFrag, track.firstChild);
            track.appendChild(afterFrag);
        }

        const slides = Array.from(track.querySelectorAll(".curved-slide"));
        let activeIdx = count >= 2 ? count : 0;
        let isAdjustingLoop = false;

        const getSetSpan = () => {
            if (count < 2) return 0;
            return slides[count].offsetLeft - slides[0].offsetLeft;
        };

        const scrollToSlide = (idx, behavior = "smooth") => {
            const target = slides[Math.max(0, Math.min(slides.length - 1, idx))];
            if (!target) return;
            const left = target.offsetLeft - (track.clientWidth - target.offsetWidth) / 2;
            track.scrollTo({ left, behavior });
        };

        const wrapIfNeeded = () => {
            if (count < 2 || isAdjustingLoop) return;
            const span = getSetSpan();
            if (span <= 0) return;
            if (activeIdx < count) {
                isAdjustingLoop = true;
                track.scrollLeft += span;
                activeIdx += count;
                isAdjustingLoop = false;
            } else if (activeIdx >= count * 2) {
                isAdjustingLoop = true;
                track.scrollLeft -= span;
                activeIdx -= count;
                isAdjustingLoop = false;
            }
        };

        const updateArc = () => {
            const trackRect = track.getBoundingClientRect();
            const center = trackRect.left + trackRect.width / 2;
            let closestIdx = 0;
            let closestAbs = Infinity;

            slides.forEach((slide, i) => {
                const rect = slide.getBoundingClientRect();
                const slideCenter = rect.left + rect.width / 2;
                const norm = (slideCenter - center) / Math.max(320, trackRect.width * 0.45);
                const clamped = Math.max(-1.5, Math.min(1.5, norm));
                const abs = Math.abs(clamped);

                if (abs < closestAbs) {
                    closestAbs = abs;
                    closestIdx = i;
                }

                const rotate = clamped * 13;
                const dropY = Math.pow(abs, 1.8) * 48;
                const scale = Math.max(0.86, 1 - abs * 0.08);
                const opacity = Math.max(0.3, Math.cos(Math.min(1.25, abs) * 0.9));

                slide.style.transform = `translateY(${dropY}px) rotate(${rotate}deg) scale(${scale})`;
                slide.style.opacity = String(opacity);
                slide.classList.toggle("is-center", abs < 0.35);
            });

            activeIdx = closestIdx;
        };

        // Prevent native HTML5 link/image drag so mouse never gets stuck
        track.querySelectorAll("a, img").forEach((el) => el.setAttribute("draggable", "false"));
        track.addEventListener("dragstart", (e) => e.preventDefault());

        // Start centered on the middle set so left & right tilted cards peek infinitely
        requestAnimationFrame(() => {
            scrollToSlide(activeIdx, "auto");
            updateArc();
        });

        // Clicking a side peeking card centers it smoothly instead of navigating immediately
        slides.forEach((slide, i) => {
            slide.addEventListener("click", (e) => {
                if (!slide.classList.contains("is-center")) {
                    e.preventDefault();
                    scrollToSlide(i, "smooth");
                }
            });
        });

        // Pointer drag to scroll with smooth glide to nearest slide on release
        let isDown = false;
        let startX = 0;
        let lastX = 0;
        let velocityX = 0;
        let scrollLeft = 0;
        let moved = false;

        const stopDrag = () => {
            if (!isDown) return;
            isDown = false;
            track.classList.remove("dragging");

            if (moved) {
                let targetIdx = activeIdx;
                if (Math.abs(velocityX) > 12) {
                    targetIdx = velocityX < 0 ? activeIdx + 1 : activeIdx - 1;
                }
                scrollToSlide(targetIdx, "smooth");
                setTimeout(() => { moved = false; }, 60);
            }
        };

        track.addEventListener("pointerdown", (e) => {
            if (e.button !== 0 || e.target.closest("button")) return;
            wrapIfNeeded();
            isDown = true;
            moved = false;
            startX = e.clientX;
            lastX = e.clientX;
            velocityX = 0;
            scrollLeft = track.scrollLeft;
            track.classList.add("dragging");
        });

        window.addEventListener("pointerup", stopDrag);
        window.addEventListener("pointercancel", stopDrag);
        window.addEventListener("blur", stopDrag);

        track.addEventListener("pointermove", (e) => {
            if (!isDown) return;
            velocityX = e.clientX - lastX;
            lastX = e.clientX;
            const walk = (e.clientX - startX) * 1.25;
            if (Math.abs(walk) > 8) moved = true;
            track.scrollLeft = scrollLeft - walk;
        });

        // Settle smoothly + silently wrap infinite loop when scroll finishes
        let scrollEndTimer = null;
        track.addEventListener("scroll", () => {
            requestAnimationFrame(updateArc);
            if (isDown || isAdjustingLoop) return;
            clearTimeout(scrollEndTimer);
            scrollEndTimer = setTimeout(() => {
                scrollToSlide(activeIdx, "smooth");
                setTimeout(() => {
                    wrapIfNeeded();
                    updateArc();
                }, 380);
            }, 130);
        }, { passive: true });

        window.addEventListener("resize", () => requestAnimationFrame(updateArc), { passive: true });

        track.addEventListener("click", (e) => {
            if (moved) {
                e.preventDefault();
                e.stopPropagation();
            }
        }, true);

        const prevBtn = document.getElementById("carouselPrev");
        const nextBtn = document.getElementById("carouselNext");
        prevBtn?.addEventListener("click", () => {
            wrapIfNeeded();
            scrollToSlide(activeIdx - 1, "smooth");
        });
        nextBtn?.addEventListener("click", () => {
            wrapIfNeeded();
            scrollToSlide(activeIdx + 1, "smooth");
        });
    }

    // 5. Projects View Switcher (Gallery vs Editorial List - Natalie Almosa touch)
    const viewButtons = document.querySelectorAll("[data-view-mode]");
    const galleryView = document.getElementById("projectsGalleryView");
    const listView = document.getElementById("projectsListView");
    if (viewButtons.length && galleryView && listView) {
        viewButtons.forEach((btn) => {
            btn.addEventListener("click", () => {
                const mode = btn.dataset.viewMode;
                viewButtons.forEach((b) => b.classList.toggle("active", b === btn));
                galleryView.classList.toggle("d-none", mode !== "gallery");
                listView.classList.toggle("d-none", mode !== "list");
            });
        });
    }

    // 6. Elastic Scroll-Stretch on Footer "İLETİŞİM" Wordmark (Spencer Gabor top-anchored reveal)
    const footerEl = document.querySelector(".curtain-footer");
    const footerWordmark = document.querySelector(".curtain-footer-wordmark");
    if (footerEl && footerWordmark) {
        const updateFooterStretch = () => {
            const rect = footerEl.getBoundingClientRect();
            const visiblePx = Math.max(0, window.innerHeight - rect.top);
            const targetH = Math.min(footerEl.offsetHeight || window.innerHeight, window.innerHeight * 0.82);
            const progress = Math.max(0, Math.min(1, visiblePx / Math.max(1, targetH)));
            // Starts flat & compressed right at the top of the footer (0.14) and stretches smoothly to 1.0
            const scaleY = 0.14 + progress * 0.86;
            footerWordmark.style.setProperty("--footer-stretch", scaleY.toFixed(4));
        };
        window.addEventListener("scroll", () => requestAnimationFrame(updateFooterStretch), { passive: true });
        window.addEventListener("resize", () => requestAnimationFrame(updateFooterStretch), { passive: true });
        updateFooterStretch();
    }

    // 7. Scroll Reveal Observer
    const revealEls = document.querySelectorAll("[data-reveal]");
    if (revealEls.length && "IntersectionObserver" in window) {
        const observer = new IntersectionObserver((entries) => {
            entries.forEach((entry) => {
                if (entry.isIntersecting) {
                    entry.target.classList.add("revealed");
                    observer.unobserve(entry.target);
                }
            });
        }, { threshold: 0.12 });
        revealEls.forEach((el) => observer.observe(el));
    } else {
        revealEls.forEach((el) => el.classList.add("revealed"));
    }
})();
