const formulario = document.getElementById("chat-formulario");
const cajaDeTexto = document.getElementById("chat-texto");
const segundosEntreRecargas = 15;
const alturaMaximaDeLaCaja = 140;

function bajarHastaElUltimoMensaje() {
    window.scrollTo(0, document.documentElement.scrollHeight);
}

function ajustarAlturaDeLaCaja() {
    cajaDeTexto.style.height = "auto";
    cajaDeTexto.style.height = Math.min(cajaDeTexto.scrollHeight, alturaMaximaDeLaCaja) + "px";
}

function recargarSiNoHayTextoEscrito() {
    if (cajaDeTexto.value.trim() === "") {
        location.reload();
    }
}

cajaDeTexto.addEventListener("keydown", function (evento) {
    const quiereEnviar = evento.key === "Enter" && !evento.shiftKey && !evento.isComposing;
    if (quiereEnviar) {
        evento.preventDefault();
        if (cajaDeTexto.value.trim() !== "") {
            formulario.requestSubmit();
        }
    }
});

cajaDeTexto.addEventListener("input", ajustarAlturaDeLaCaja);

bajarHastaElUltimoMensaje();
setInterval(recargarSiNoHayTextoEscrito, segundosEntreRecargas * 1000);
