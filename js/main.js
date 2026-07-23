(function($) {

	"use strict";

	let fullHeight = function () {

		$('.js-fullheight').css('height', $(globalThis).height());

		$(globalThis).resize(function(){
			$('.js-fullheight').css('height', $(globalThis).height());
		});

	};
	fullHeight();

	$('#sidebarCollapse').on('click', function () {
      $('#sidebar').toggleClass('active');
  });

	//// Evento para alternar la clase 'active' en el sidebar
	//$('#sidebarCollapse').on('click', function () {
	//	$('#sidebar').toggleClass('active');
	//	$('#toggle').toggleClass('active');

	//	// Seleccionamos el icono dentro del botón y alternamos su clase
	//	const icon = $(this).find('i');
	//	if (icon.hasClass('bi-caret-left-fill')) {
	//		icon.removeClass('bi-caret-left-fill').addClass('bi-caret-right-fill');
	//	} else {
	//		icon.removeClass('bi-caret-right-fill').addClass('bi-caret-left-fill');
	//	}
	//});

	//$('#sidebarCollapseMobile').on('click', function () {
	//	$('#sidebar').toggleClass('active');
	//	$('#toggle').toggleClass('active');

	//	// Seleccionamos el icono dentro del botón y alternamos su clase
	//	const icon = $(this).find('i');
	//	if (icon.hasClass('bi-caret-left-fill')) {
	//		icon.removeClass('bi-caret-left-fill').addClass('bi-caret-right-fill');
	//	} else {
	//		icon.removeClass('bi-caret-right-fill').addClass('bi-caret-left-fill');
	//	}
	//});

	// Cierra otros menús desplegables al abrir uno nuevo
	$('.collapse').on('show.bs.collapse', function () {
		$('.collapse').not(this).collapse('hide');
	});

})(jQuery);
