function showMessage() {
    const name = document.getElementById("userName")?.value.trim();
    const email = document.getElementById("userEmail")?.value.trim();
    const message = document.getElementById("userMessage")?.value.trim();

    if (!name || !email || !message) {
        createToast("Please fill in all fields 💌");
        return;
    }

    createToast("✨ Message prepared successfully!");

    document.getElementById("userName").value = "";
    document.getElementById("userEmail").value = "";
    document.getElementById("userMessage").value = "";
}

function createToast(text) {
    const oldToast = document.querySelector(".px-toast");

    if (oldToast) {
        oldToast.remove();
    }

    const toast = document.createElement("div");
    toast.className = "px-toast";
    toast.innerHTML = text;

    document.body.appendChild(toast);

    setTimeout(() => {
        toast.classList.add("show");
    }, 100);

    setTimeout(() => {
        toast.classList.remove("show");

        setTimeout(() => {
            toast.remove();
        }, 400);

    }, 2600);
}

document.addEventListener("DOMContentLoaded", () => {
    const cards = document.querySelectorAll(".px-about-card, .px-step-card, .px-contact-item");

    cards.forEach((card) => {
        card.addEventListener("mouseenter", () => {
            card.style.transform = "translateY(-6px)";
        });

        card.addEventListener("mouseleave", () => {
            card.style.transform = "translateY(0)";
        });
    });
});