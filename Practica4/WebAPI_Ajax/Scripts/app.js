$(document).ready(function () {
    const apiBaseUrl = window.location.origin + "/api";

    function showLoading(buttonId) {
        $(buttonId).prop('disabled', true).text('Cargando...');
    }

    function hideLoading(buttonId, originalText) {
        $(buttonId).prop('disabled', false).text(originalText);
    }

    function showError(message) {
        alert('Error: ' + message);
    }

    $("#btn-chiste").click(function () {
        showLoading("#btn-chiste");
        
        $.get(`${apiBaseUrl}/chiste/obteneraleatoria`)
            .done(function (data) {
                $("#chiste-text").text(data.Texto);
                $("#chiste-content").fadeIn();
            })
            .fail(function (xhr, status, error) {
                showError('No se pudo obtener el chiste. ' + error);
            })
            .always(function () {
                hideLoading("#btn-chiste", "Obtener Chiste");
            });
    });

    $("#btn-dato").click(function () {
        showLoading("#btn-dato");
        
        $.get(`${apiBaseUrl}/dato/obteneraleatorio`)
            .done(function (data) {
                $("#dato-text").text(data.Texto);
                $("#dato-content").fadeIn();
            })
            .fail(function (xhr, status, error) {
                showError('No se pudo obtener el dato curioso. ' + error);
            })
            .always(function () {
                hideLoading("#btn-dato", "Obtener Dato");
            });
    });

    $("#btn-adivinanza").click(function () {
        showLoading("#btn-adivinanza");
        
        $.get(`${apiBaseUrl}/adivinanza/obteneraleatoria`)
            .done(function (data) {
                $("#adivinanza-text").text(data.Pregunta);
                $("#adivinanza-id").val(data.Id);
                $("#respuesta-input").val("");
                $("#adivinanza-content").fadeIn();
                $("#resultado-content").hide().empty();
            })
            .fail(function (xhr, status, error) {
                showError('No se pudo obtener la adivinanza. ' + error);
            })
            .always(function () {
                hideLoading("#btn-adivinanza", "Nueva Adivinanza");
            });
    });

    $("#btn-verificar").click(function () {
        const respuesta = $("#respuesta-input").val().trim();
        const adivinanzaId = $("#adivinanza-id").val();

        if (!respuesta) {
            alert("Por favor ingresa una respuesta.");
            return;
        }

        showLoading("#btn-verificar");

        const requestData = {
            Id: parseInt(adivinanzaId),
            RespuestaUsuario: respuesta
        };

        $.ajax({
            url: `${apiBaseUrl}/adivinanza/verificarrespuesta`,
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify(requestData),
            success: function (data) {
                let resultHtml = "";
                if (data.EsCorrecta) {
                    resultHtml = `
                        <div class="alert alert-success">
                            <h5>Correcto!</h5>
                            <p>Muy bien! Tu respuesta "${respuesta}" es correcta.</p>
                        </div>
                    `;
                } else {
                    resultHtml = `
                        <div class="alert alert-danger">
                            <h5>Incorrecto!</h5>
                            <p>Tu respuesta: "${respuesta}"</p>
                            <p><strong>Respuesta correcta:</strong> ${data.RespuestaCorrecta}</p>
                        </div>
                    `;
                }
                $("#resultado-content").html(resultHtml).fadeIn();
            },
            error: function (xhr, status, error) {
                showError('No se pudo verificar la respuesta. ' + error);
            },
            complete: function () {
                hideLoading("#btn-verificar", "Verificar Respuesta");
            }
        });
    });

    $("#respuesta-input").keypress(function (e) {
        if (e.which === 13) {
            $("#btn-verificar").click();
        }
    });

    setTimeout(function () {
        $("#btn-chiste").click();
    }, 500);

    setTimeout(function () {
        $("#btn-dato").click();
    }, 1000);

    setTimeout(function () {
        $("#btn-adivinanza").click();
    }, 1500);
});
