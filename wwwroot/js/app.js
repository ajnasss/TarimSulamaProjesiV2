// app.js

// Dinamik uygulama işlevselliği için başlangıç kodları.
console.log("App.js yüklendi ve çalışıyor!");

// Örnek: Dinamik navigasyon davranışı
const navLinks = document.querySelectorAll("nav ul li a");
navLinks.forEach(link => {
    link.addEventListener("click", event => {
        console.log(`${link.textContent} sayfasına yönlendiriliyor.`);
    });
});

// Örnek: Modal açma/kapama işlevi
const openModalButtons = document.querySelectorAll(".open-modal");
const modal = document.querySelector(".modal");
const closeModalButton = document.querySelector(".close-modal");

if (modal) {
    openModalButtons.forEach(button => {
        button.addEventListener("click", () => {
            modal.classList.add("visible");
        });
    });

    closeModalButton.addEventListener("click", () => {
        modal.classList.remove("visible");
    });
}