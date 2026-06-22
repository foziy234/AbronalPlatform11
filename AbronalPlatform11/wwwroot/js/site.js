// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification/
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

document.addEventListener('DOMContentLoaded', function () {
    // በካርዶች ላይ ለስላሳ አኒሜሽን ለመጨመር
    // ይህ ኮድ ተጠቃሚው ማውሱን በካርዱ ላይ ሲያደርግ ጥላውን (shadow) ይጨምራል
    const cards = document.querySelectorAll('.card');

    cards.forEach(card => {
        card.addEventListener('mouseover', () => {
            card.classList.add('shadow-lg');
        });

        card.addEventListener('mouseout', () => {
            card.classList.remove('shadow-lg');
        });
    });

    // ተጨማሪ: ሎግ-አውት ሊንክ ላይ ሲጫኑ ትንሽ አኒሜሽን እንዲኖረው ማድረግ ከፈለግክ
    const logoutBtn = document.querySelector('button[type="submit"].text-danger');
    if (logoutBtn) {
        logoutBtn.addEventListener('click', function () {
            this.innerHTML = "እየወጣ...";
        });
    }
});