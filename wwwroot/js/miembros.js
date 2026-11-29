document.querySelectorAll("form.miembro-acciones").forEach(function (formulario) {
    const selectorDeRol = formulario.querySelector("select");
    const botonGuardar = formulario.querySelector("button");
    const rolGuardado = selectorDeRol.querySelector("option[selected]").value;

    function actualizarBoton() {
        botonGuardar.disabled = selectorDeRol.value === rolGuardado;
    }

    selectorDeRol.addEventListener("change", actualizarBoton);
    actualizarBoton();
});
