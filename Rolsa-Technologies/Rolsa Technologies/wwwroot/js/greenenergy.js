// Selects all anchor links that start with a '#'
document.querySelectorAll('a[href^="#"]').forEach(anchor => {

    // Adds a click event listner for each anchor
    anchor.addEventListener('click', function (e) {
        e.preventDefault(); // Prevents a deafult jump

        // Gets elemnt by ID
        const target = document.querySelector(this.getAttribute('href'));
        const offset = 60; // offset for navbar
        const bodyTop = document.body.getBoundingClientRect().top; //Top of page
        const elementTop = target.getBoundingClientRect().top; // Top of target
        const scrollToPosition = elementTop - bodyTop - offset; // Final scroll position

        // Adds smooth scroll to target position
        window.scrollTo({
            top: scrollToPosition,
            behavior: 'smooth'
        });
    });
});
