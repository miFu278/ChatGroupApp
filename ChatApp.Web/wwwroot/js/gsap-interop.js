window.gsapInterop = {
    initLandingPageScroll: function() {
        if (typeof gsap === 'undefined' || typeof ScrollTrigger === 'undefined') return;
        
        gsap.registerPlugin(ScrollTrigger);
        
        // Clear previous triggers if re-initialized
        ScrollTrigger.getAll().forEach(t => t.kill());

        // Simple reveal animation for features
        const features = gsap.utils.toArray('.feature-card');
        if(features.length > 0) {
            gsap.fromTo(features, 
                { opacity: 0, y: 40 },
                { 
                    opacity: 1, 
                    y: 0, 
                    duration: 0.8, 
                    stagger: 0.15, 
                    ease: "power3.out",
                    scrollTrigger: {
                        trigger: ".features-container",
                        start: "top 80%"
                    }
                }
            );
        }
        
        // Hero element fade up
        gsap.fromTo('.hero-anim',
            { opacity: 0, y: 30 },
            { opacity: 1, y: 0, duration: 1, stagger: 0.2, ease: "power4.out", delay: 0.2 }
        );
    },
    
    animateMessageEntry: function(elementId) {
        if (typeof gsap === 'undefined') return;
        
        const el = document.getElementById(elementId);
        if (el) {
            gsap.fromTo(el,
                { opacity: 0, y: 20, scale: 0.95 },
                { opacity: 1, y: 0, scale: 1, duration: 0.4, ease: "back.out(1.5)" }
            );
        }
    },
    
    scrollToBottom: function(containerId) {
        const container = document.getElementById(containerId);
        if (container) {
            // Using gsap for smooth scrolling
            gsap.to(container, {
                scrollTo: { y: "max" }, // if ScrollToPlugin is loaded. Otherwise just DOM scroll
                duration: 0.5,
                ease: "power2.out"
            });
            // Fallback native
            container.scrollTop = container.scrollHeight;
        }
    },
    
    initMagneticParallax: function(elementId) {
        if (typeof gsap === 'undefined') return;
        const el = document.getElementById(elementId);
        if (!el) return;

        const baseRotateX = 55;
        const baseRotateZ = -35;
        
        gsap.set(el, { rotationX: baseRotateX, rotationZ: baseRotateZ, z: 0 });

        const wrapper = el.closest('.isometric-wrapper') || document.body;
        
        wrapper.addEventListener('mouseenter', () => {
            // Exploded 3D view: children pop out along the Z axis
            const children = Array.from(el.children);
            children.forEach((child, i) => {
                gsap.to(child, {
                    z: 30 + (i * 15), // Stagger depth based on element order
                    scale: 1.02,
                    duration: 0.8,
                    ease: "back.out(1.5)",
                    delay: i * 0.05
                });
            });
        });

        wrapper.addEventListener('mousemove', (e) => {
            const rect = wrapper.getBoundingClientRect();
            const x = (e.clientX - rect.left) / rect.width - 0.5; // -0.5 to 0.5
            const y = (e.clientY - rect.top) / rect.height - 0.5; // -0.5 to 0.5

            gsap.to(el, {
                rotationX: baseRotateX - y * 20,
                rotationY: x * 20,
                rotationZ: baseRotateZ + x * 10,
                z: 40, // Lift card
                duration: 0.5,
                ease: "power2.out",
                boxShadow: "-40px 60px 0px rgba(74, 59, 50, 0.1), 0 0 60px rgba(135, 206, 250, 0.3)"
            });
        });

        wrapper.addEventListener('mouseleave', () => {
            gsap.to(el, {
                rotationX: baseRotateX,
                rotationY: 0,
                rotationZ: baseRotateZ,
                z: 0,
                duration: 1,
                ease: "power3.out",
                boxShadow: "-20px 20px 0px rgba(74, 59, 50, 0.15)"
            });
            
            // Reset children
            const children = Array.from(el.children);
            gsap.to(children, {
                z: 0,
                scale: 1,
                duration: 0.8,
                ease: "power3.out"
            });
        });
    }
};
