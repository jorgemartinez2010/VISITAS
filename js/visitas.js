
window.onbeforeunload = function (e) {
    localStorage.setItem('scrollpos', window.scrollY);
};

const scrollY = localStorage.getItem('scrollpos');
if (scrollY) {
    requestAnimationFrame(() => {
        window.scrollTo({ top: scrollY, behavior: 'instant' });
    });
};

$(document).ready(function () {
    reactivarValidacionSelect();
});

function ConvertToImage(SaveTableImage) {
    const idTable = document.getElementById("gvTiendas")

    html2canvas(idTable).then(function (canvas) {
        var base64 = canvas.toDataURL();
        $("[id*=hfImageData]").val(base64);
        __doPostBack(SaveTableImage.name, "");
    });
}

function filtrarGridview(input, gridId) {

    let filtroTexto = input.value.toLowerCase();
    let tabla = document.getElementById(gridId);
    aplicarFiltro(filtroTexto, tabla);

}

function aplicarFiltro(filtroTexto, tabla) {

    let filas = tabla.getElementsByTagName("tr");

    let totalFilasOriginal = filas.length - 1;
    let totalFilasVisibles = 0;

    for (let i = 1; i < filas.length; i++) {
        let mostrarFila = false;
        let celdas = filas[i].getElementsByTagName("td");

        for (let celda of celdas) {
            let contenido = celda.textContent || celda.innerText;
            if (contenido.toLowerCase().includes(filtroTexto)) {
                mostrarFila = true;
                break;
            }
        }

        filas[i].style.display = mostrarFila ? "" : "none";

        if (mostrarFila) {
            totalFilasVisibles++;
        }
    }

    document.getElementById("lblTotalRegistros").innerText = actualizarMensajeFiltrado(totalFilasVisibles, totalFilasOriginal);

    obtenerFilasVisibles(totalFilasVisibles, totalFilasOriginal);
    document.getElementById('hfLastSearch').value = filtroTexto;
}

function actualizarMensajeFiltrado(totalFilasVisibles, totalFilasOriginal) {
    if (totalFilasVisibles > 0) {
        let notaFiltrado = totalFilasOriginal === totalFilasVisibles ? "" : `(filtrado de ${totalFilasOriginal} registros totales)`;
        return `Mostrando ${1} a ${totalFilasVisibles} de ${totalFilasVisibles} registros ${notaFiltrado}`;
    } else {
        return `No se encontraron resultados (filtrado de ${totalFilasOriginal} registros totales)`;
    }
}

function obtenerFilasVisibles(totalFilasVisibles, totalFilasOriginal) {
    filasVisibles = [];

    if (totalFilasOriginal != totalFilasVisibles) {
        document.querySelectorAll('#gvTiendas tbody tr').forEach(function (tr) {
            if (tr.offsetParent !== null) {
                var id = tr.querySelector('td');
                if (id) filasVisibles.push(id.textContent);
            }
        });
    }
    document.getElementById('hfVisibleIds').value = filasVisibles.join(',');
}

function reactivarValidacionSelect() {
    document.querySelectorAll('select[required]').forEach(function (select) {
        select.addEventListener('invalid', function (e) {
            e.preventDefault(); // evita el mensaje nativo de validacion de html

            const select2Container = select.nextElementSibling; // contenedor .select2
            const selection = select2Container.querySelector('.select2-selection');

            // Enfocar el select visible
            selection.focus();

            // Agregar clase visual
            selection.classList.add('is-invalid');

            // Mostrar mensaje si no existe
            if (!select2Container.nextElementSibling || !select2Container.nextElementSibling.classList.contains('field-error')) {
                const errorSpan = document.createElement('span');
                errorSpan.className = 'field-error text-danger';
                errorSpan.textContent = 'Este campo es requerido';
                select2Container.parentNode.insertBefore(errorSpan, select2Container.nextSibling);
            }
        });

        // Elimina el error al escoger una opcion
        select.addEventListener('change', function () {
            const select2Container = select.nextElementSibling;
            const selection = select2Container.querySelector('.select2-selection');
            selection.classList.remove('is-invalid');

            const errorSpan = select2Container.nextElementSibling;
            if (errorSpan && errorSpan.classList.contains('field-error')) {
                errorSpan.remove();
            }
        });
    });
}


if (typeof (Sys) !== "undefined") {
    Sys.Application.add_load(function () {
        $('select.select2').each(function () {
            if ($(this).hasClass("select2-hidden-accessible")) {
                $(this).select2('destroy');
            }
            $(this).select2({
                placeholder: 'Selecciona una opción',
                allowClear: true
            });
        });
    });

    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function (sender, args) {
        var dataItems = args.get_dataItems();
        for (var key in dataItems) {
            var value = dataItems[key];
            //Busca que UpdatePanel se actualizo para ver que codigo ejecuta
            if (value === "PanelFiltros") {
                reactivarValidacionSelect();
            } else if(value === "PanelTabla"){
                var tablaId = document.getElementById('updGrid');
                if (tablaId) {
                    let tabla = document.getElementById('gvTiendas');
                    let texto = document.getElementById('TbSearchTextBox').value;
                    aplicarFiltro(texto, tabla);
                }
            }
        }
    });

    /*
        se utilizaba para actualizar la tabla cuando habia texto en el buscador
        y se hace un postback
            var tablaId = document.getElementById('updGrid');
            if (tablaId) {
                let tabla = document.getElementById('gvTiendas');
                let texto = document.getElementById('TbSearchTextBox').value;
                aplicarFiltro(texto, tabla);
            }
    */
}


/*
const visitas = (function () {
    function recoverScrollAfterReload() {
        window.onbeforeunload = function (e) {
            localStorage.setItem('scrollpos', window.scrollY);
        };

        const scrollY = localStorage.getItem('scrollpos');
        if (scrollY) {
            requestAnimationFrame(() => {
                window.scrollTo({ top: scrollY, behavior: 'instant' });
            });
        };
    }
    function documentReady() {
        $(document).ready(function () {
            enableSelectValidation();
        });
    }
    function enableSelectValidation() {
        document.querySelectorAll('select[required]').forEach(function (select) {
            select.addEventListener('invalid', function (e) {
                e.preventDefault(); // evita el mensaje nativo de validacion de html

                const select2Container = select.nextElementSibling; // contenedor .select2
                const selection = select2Container.querySelector('.select2-selection');

                // Enfocar el select visible
                selection.focus();

                // Agregar clase visual
                selection.classList.add('is-invalid');

                // Mostrar mensaje si no existe
                if (!select2Container.nextElementSibling || !select2Container.nextElementSibling.classList.contains('field-error')) {
                    const errorSpan = document.createElement('span');
                    errorSpan.className = 'field-error text-danger';
                    errorSpan.textContent = 'Este campo es requerido';
                    select2Container.parentNode.insertBefore(errorSpan, select2Container.nextSibling);
                }
            });

            // Elimina el error al escoger una opcion
            select.addEventListener('change', function () {
                const select2Container = select.nextElementSibling;
                const selection = select2Container.querySelector('.select2-selection');
                selection.classList.remove('is-invalid');

                const errorSpan = select2Container.nextElementSibling;
                if (errorSpan && errorSpan.classList.contains('field-error')) {
                    errorSpan.remove();
                }
            });
        });
    }
    function convertToImage(SaveTableImage) {
        const idTable = document.getElementById("gvTiendas")

        html2canvas(idTable).then(function (canvas) {
            var base64 = canvas.toDataURL();
            $("[id*=hfImageData]").val(base64);
            __doPostBack(SaveTableImage.name, "");
        });
    }
    function filtrarGridview(input, gridId) {

        let filtroTexto = input.value.toLowerCase();
        let tabla = document.getElementById(gridId);
        aplicarFiltro(filtroTexto, tabla);

    }
    function aplicarFiltro(filtroTexto, tabla) {

        let filas = tabla.getElementsByTagName("tr");

        let totalFilasOriginal = filas.length - 1;
        let totalFilasVisibles = 0;

        for (let i = 1; i < filas.length; i++) {
            let mostrarFila = false;
            let celdas = filas[i].getElementsByTagName("td");

            for (let celda of celdas) {
                let contenido = celda.textContent || celda.innerText;
                if (contenido.toLowerCase().includes(filtroTexto)) {
                    mostrarFila = true;
                    break;
                }
            }

            filas[i].style.display = mostrarFila ? "" : "none";

            if (mostrarFila) {
                totalFilasVisibles++;
            }
        }

        document.getElementById("lblTotalRegistros").innerText = actualizarMensajeFiltrado(totalFilasVisibles, totalFilasOriginal);

        obtenerFilasVisibles(totalFilasVisibles, totalFilasOriginal);
        document.getElementById('hfLastSearch').value = filtroTexto;
    }
    function actualizarMensajeFiltrado(totalFilasVisibles, totalFilasOriginal) {
        if (totalFilasVisibles > 0) {
            let notaFiltrado = totalFilasOriginal === totalFilasVisibles ? "" : `(filtrado de ${totalFilasOriginal} registros totales)`;
            return `Mostrando ${1} a ${totalFilasVisibles} de ${totalFilasVisibles} registros ${notaFiltrado}`;
        } else {
            return `No se encontraron resultados (filtrado de ${totalFilasOriginal} registros totales)`;
        }
    }
    function obtenerFilasVisibles(totalFilasVisibles, totalFilasOriginal) {
        filasVisibles = [];

        if (totalFilasOriginal != totalFilasVisibles) {
            document.querySelectorAll('#gvTiendas tbody tr').forEach(function (tr) {
                if (tr.offsetParent !== null) {
                    var id = tr.querySelector('td');
                    if (id) filasVisibles.push(id.textContent);
                }
            });
        }
        document.getElementById('hfVisibleIds').value = filasVisibles.join(',');
    }

    return {
        init: function () {
            recoverScrollAfterReload();
            documentReady();
            filtrarGridview();
            convertToImage();
        }
    };
})();
*/