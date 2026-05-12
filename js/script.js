
function onClickMenu() {

    let contenedor = document.getElementById("sidebar-container");

    if (contenedor.style.display == "none" || contenedor.style.display == "")
        contenedor.style.display = "block";
    else
        contenedor.style.display = "none";

    return true;
}
