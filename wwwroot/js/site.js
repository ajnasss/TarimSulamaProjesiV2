// site.js

// Sayfa genelinde kullanılan işlevler ve dinamik özellikler.
console.log("Site.js yüklendi ve çalışıyor!");

// Örnek: Tema değiştirme işlevi
const themeToggle = document.querySelector(".theme-toggle");
if (themeToggle) {
    themeToggle.addEventListener("click", () => {
        document.body.classList.toggle("dark-theme");
        console.log("Tema değiştirildi.");
    });
}

// Örnek: Form doğrulama
const form = document.querySelector("form");
if (form) {
    form.addEventListener("submit", event => {
        const inputs = form.querySelectorAll("input[required]");
        let isValid = true;
        inputs.forEach(input => {
            if (!input.value.trim()) {
                isValid = false;
                input.classList.add("error");
            } else {
                input.classList.remove("error");
            }
        });

        if (!isValid) {
            event.preventDefault();
            alert("Lütfen tüm zorunlu alanları doldurun.");
        }
    });
}