// Wait for page to load
document.addEventListener("DOMContentLoaded", function () {
    const body = document.body

    // Dark Mode
    function toggleDarkMode() {
        body.classList.toggle("dark-mode"); // Toggle the dark mode class
        localStorage.setItem("theme", body.classList.contains("dark-mode") ? "dark" : "light"); // Saves the mode in local storage
    }

    // Applys the dark mode
    if (localStorage.getItem("theme") == "dark") { // Checks if the user previously selected dark mode
        body.classList.add("dark-mode"); // Adds dark mode to the body
    }

    // Makes the dark mode function accesible globally throughout the code
    window.toggleDarkMode = toggleDarkMode;

    // High Contrast Mode
    function toggleHighContast() {
        body.classList.toggle("high-contrast"); // Toggle the high contrast class
        localStorage.setItem("contrastMode", body.classList.contains("high-contrast") ? "high-contrast" : "normal"); // Saves the mode in the local storage
    }

    // Applys high contrast mode
    if (localStorage.getItem("contrastMode") === "high-contrast") { // Checks if the user previously selected high contrast mode
        body.classList.add("high-contrast"); // Adds high contrast mode to the body
    }

    // Makes the high contrast fucntion accessible globally throughout the code
    window.toggleHighContast = toggleHighContast;

    // Text to speech
    function speakText() {
        let text = document.body.innerText; // Gets all the visible text 
        let speech = new SpeechSynthesisUtterance(text); // Creates a speech object
        speech.lang = 'en-GB'; // Sets the lanuage to English Great Britain
        window.speechSynthesis.speak(speech); // Speak the text
    }

    // Makes the text to speech fucntion accessible globally throughout the code
    window.speakText = speakText;

    function changeFontSize(action) {
        const html = document.documentElement; // Gets the root html element
        const currentHtmlSize = parseFloat(getComputedStyle(html).fontSize); // Gets current font size
        let newHtmlSize = currentHtmlSize; // Sets new size based on current size

        // Increases or decreases root font size
        if (action === 'increase') {
            newHtmlSize += 2; // Increase by 2px
        } else if (action === 'decrease') {
            newHtmlSize -= 2; // Decrease by 2px
        }

        html.style.fontSize = newHtmlSize + 'px'; // Apply new root font size

        // Selects all elements that may use px-based font sizes
        const textElements = document.querySelectorAll('p, h1, h2, h3, h4, h5, h6, .para, .card-content, li, a, span, button');

        textElements.forEach(el => {
            const style = window.getComputedStyle(el); // Gets computed style of element
            const currentSize = parseFloat(style.fontSize); // Gets current px size
            const unit = style.fontSize.replace(currentSize, '').trim(); // Gets the unit (px, rem, etc)

            if (unit === 'px') { // Checks if it's using px
                let newSize = currentSize;

                if (action === 'increase') {
                    newSize += 2; // Increase px font size
                } else if (action === 'decrease') {
                    newSize -= 2; // Decrease px font size
                }

                el.style.fontSize = newSize + 'px'; // Apply new px font size
            }
        });
    }

    // Makes the font adjustment function accessible globally
    window.changeFontSize = changeFontSize;


})

// Toggle font size submenu
function toggleFontSizeMenu() {
    const menu = document.getElementById('font-size-menu'); // Gets the font size menu bu Id
    menu.classList.toggle('show'); // Displays the font size menu
}

// Toggle full menu collapse
document.addEventListener("DOMContentLoaded", function () {
    const toolbar = document.getElementById('accessibility-toolbar'); //  Gets the accessibilty toolbar by Id
    const toggleBtn = document.getElementById('accessibility-toggle');  // Gets the accessibility toggle by Id

    toggleBtn.addEventListener('click', function () { // Adds a event lister for a user click
        toolbar.classList.toggle('collapsed'); // Closes the accessibilty menu
    });

    // auto-collapse on small screens
    if (window.innerWidth < 768) { // Checks if the screen width is less that 768
        toolbar.classList.add('collapsed'); // Closes the accessibilty menu
    }

    // Auto-close font size submenu when clicking outside
    document.addEventListener("click", function (e) { 
        const menu = document.getElementById("font-size-menu");
        const button = document.querySelector(".toolbar-group > button");
        if (!menu.contains(e.target) && !button.contains(e.target)) {
            menu.classList.remove("show");
        }
    });
});
