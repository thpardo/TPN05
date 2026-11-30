// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

const Registrar = document.getElementById("registrarForm");
Registrar.addEventListener("submit", (event) => 
{
    event.preventDefault();
    console.log("Se intentó enviar el formulario");
    const NombreUsuario = document.getElementById("NombreUsuario").value;
    const Contraseña = document.getElementById("Contraseña").value;
    const Nombre = document.getElementById("Nombre").value;
    const Apellido = document.getElementById("Apellido").value;
    if (NombreUsuario && Contraseña && Nombre && Apellido)
    {
        console.log("Todos los campos están completos. Se puede enviar el formulario.");
        Registrar.submit();
    }
    else
    {
        document.getElementById("errorMessage").textContent = "Por favor, complete todos los campos.";
    }
}
);

    const publicaciones = document.getElementById("publicaciones");
    const botonVerMas = document.getElementById("verMas");
    const errorVerMas = document.getElementById("errorVerMas");
    const errorMeGusta = document.getElementById("errorMeGusta");
    const tokenMeGusta = document.querySelector("#formularioTokenMeGusta input[name='__RequestVerificationToken']").value;
    let desde = publicaciones.querySelectorAll(".card").length;

    function mostrarComentario(contenedor, comentario) {
        const mensajeVacio = contenedor.querySelector(".sin-comentarios");
        if (mensajeVacio) {
            mensajeVacio.remove();
        }

        const elemento = document.createElement("p");
        const autor = document.createElement("strong");
        autor.textContent = comentario.nombreUsuario;

        const fecha = document.createElement("small");
        fecha.className = "text-muted";
        fecha.textContent = new Date(comentario.fechaComentario).toLocaleString("es-AR");

        elemento.append(autor, document.createTextNode(`: ${comentario.texto} `), fecha);
        contenedor.append(elemento);
    }

    publicaciones.addEventListener("click", async (evento) => {
        const boton = evento.target.closest(".boton-me-gusta");
        if (!boton) {
            return;
        }

        boton.disabled = true;
        errorMeGusta.textContent = "";
        const datos = new URLSearchParams();
        datos.append("idPublicacion", boton.dataset.idPublicacion);
        datos.append("__RequestVerificationToken", tokenMeGusta);

        try {
            const respuesta = await fetch('@Url.Action("DarMeGusta", "Home")', {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded" },
                body: datos
            });

            if (!respuesta.ok) {
                throw new Error("No se pudo actualizar el Me gusta.");
            }

            const resultado = await respuesta.json();
            boton.setAttribute("aria-pressed", resultado.meGusta);
            boton.textContent = resultado.meGusta ? "Ya no me gusta" : "Me gusta";
            boton.closest(".card-body").querySelector(".cantidad-me-gusta").textContent = resultado.cantidad;
        } catch (error) {
            errorMeGusta.textContent = error.message;
        } finally {
            boton.disabled = false;
        }
    });

    publicaciones.addEventListener("submit", async (evento) => {
        const formulario = evento.target.closest(".form-comentario");
        if (!formulario) {
            return;
        }

        evento.preventDefault();
        const boton = formulario.querySelector("button[type='submit']");
        const error = formulario.querySelector(".error-comentario");
        const tarjeta = formulario.closest(".card");
        const listaComentarios = tarjeta.querySelector(".comentarios");
        boton.disabled = true;
        error.textContent = "";

        const datos = new URLSearchParams();
        datos.append("idPublicacion", formulario.dataset.idPublicacion);
        datos.append("texto", formulario.querySelector("textarea[name='texto']").value);
        datos.append("__RequestVerificationToken", tokenMeGusta);

        try {
            const respuesta = await fetch('@Url.Action("AgregarComentario", "Home")', {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded" },
                body: datos
            });

            if (!respuesta.ok) {
                throw new Error("No se pudo publicar el comentario.");
            }

            const comentario = await respuesta.json();
            mostrarComentario(listaComentarios, comentario);
            formulario.reset();
        } catch (errorPeticion) {
            error.textContent = errorPeticion.message;
        } finally {
            boton.disabled = false;
        }
    });

    if (desde < 10) {
        botonVerMas.hidden = true;
    }

    botonVerMas.addEventListener("click", async () => {
        botonVerMas.disabled = true;
        errorVerMas.textContent = "";

        try {
            const respuesta = await fetch(`@Url.Action("ObtenerMas", "Home")?desde=${desde}`);
            if (!respuesta.ok) {
                throw new Error("No se pudieron cargar más publicaciones.");
            }

            const resultado = await respuesta.json();
            for (const publicacion of resultado.publicaciones) {
                const tarjeta = document.createElement("div");
                tarjeta.className = "card mb-3";
                tarjeta.id = `publicacion-${publicacion.id}`;

                const imagen = document.createElement("img");
                imagen.src = publicacion.imagen;
                imagen.alt = publicacion.titulo;
                imagen.className = "card-img-top";

                const cuerpo = document.createElement("div");
                cuerpo.className = "card-body";

                const titulo = document.createElement("h5");
                titulo.className = "card-title";
                titulo.textContent = publicacion.titulo;

                const descripcion = document.createElement("p");
                descripcion.className = "card-text";
                descripcion.textContent = publicacion.descripcion;

                const datos = document.createElement("small");
                datos.className = "text-muted";
                datos.textContent = `Publicado por ${publicacion.nombreUsuario} el ${new Date(publicacion.fechaPublicacion).toLocaleString("es-AR")}`;

                const botonMeGusta = document.createElement("button");
                botonMeGusta.type = "button";
                botonMeGusta.className = "btn btn-outline-primary boton-me-gusta";
                botonMeGusta.dataset.idPublicacion = publicacion.id;
                botonMeGusta.setAttribute("aria-pressed", publicacion.leGustaAlUsuario);
                botonMeGusta.textContent = publicacion.leGustaAlUsuario ? "Ya no me gusta" : "Me gusta";

                const cantidadMeGusta = document.createElement("span");
                cantidadMeGusta.className = "cantidad-me-gusta";
                cantidadMeGusta.textContent = publicacion.cantidadMeGusta;

                const comentarios = document.createElement("div");
                comentarios.className = "comentarios mt-3";
                comentarios.id = `comentarios-${publicacion.id}`;
                if (publicacion.comentarios.length === 0) {
                    const mensajeVacio = document.createElement("p");
                    mensajeVacio.className = "sin-comentarios";
                    mensajeVacio.textContent = "Todavía no hay comentarios.";
                    comentarios.append(mensajeVacio);
                } else {
                    for (const comentario of publicacion.comentarios) {
                        mostrarComentario(comentarios, comentario);
                    }
                }

                const formularioComentario = document.createElement("form");
                formularioComentario.className = "form-comentario mt-2";
                formularioComentario.dataset.idPublicacion = publicacion.id;

                const textoComentario = document.createElement("textarea");
                textoComentario.className = "form-control mb-2";
                textoComentario.name = "texto";
                textoComentario.rows = 2;
                textoComentario.placeholder = "Escribe un comentario...";
                textoComentario.required = true;

                const botonComentar = document.createElement("button");
                botonComentar.type = "submit";
                botonComentar.className = "btn btn-primary btn-sm";
                botonComentar.textContent = "Comentar";

                const errorComentario = document.createElement("p");
                errorComentario.className = "text-danger error-comentario";
                errorComentario.setAttribute("role", "alert");

                formularioComentario.append(textoComentario, botonComentar, errorComentario);

                cuerpo.append(titulo, descripcion, datos, botonMeGusta, cantidadMeGusta, " Me gusta",
                    comentarios, formularioComentario);
                tarjeta.append(imagen, cuerpo);
                publicaciones.append(tarjeta);
            }

            desde += resultado.publicaciones.length;
            botonVerMas.hidden = !resultado.hayMas;
        } catch (error) {
            errorVerMas.textContent = error.message;
        } finally {
            botonVerMas.disabled = false;
        }
    });