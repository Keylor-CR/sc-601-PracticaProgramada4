using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;
using WebAPI_Ajax.Models;

namespace WebAPI_Ajax.Controllers
{
    public class AdivinanzaController : ApiController
    {
        private static List<Adivinanza> adivinanzas = new List<Adivinanza>
        {
            new Adivinanza { Id = 1, Pregunta = "Blanca por dentro, verde por fuera. ¿Qué es?", Respuesta = "la pera" },
            new Adivinanza { Id = 2, Pregunta = "Oro parece, plata no es. ¿Qué es?", Respuesta = "el plátano" },
            new Adivinanza { Id = 3, Pregunta = "Vuelo de noche, duermo en el día y nunca verás plumas en ala mía. ¿Qué soy?", Respuesta = "el murciélago" }
        };

        [HttpGet]
        [Route("api/adivinanza/obteneraleatoria")]
        public IHttpActionResult GetRandom()
        {
            var random = new System.Random();
            int index = random.Next(adivinanzas.Count);
            var adivinanza = adivinanzas[index];

            return Ok(new { adivinanza.Id, adivinanza.Pregunta });
        }

        // POST api/adivinanza/verificarrespuesta
        [HttpPost]
        [Route("api/adivinanza/verificarrespuesta")]
        public IHttpActionResult VerificarRespuesta([FromBody] AdivinanzaRespuestaRecibida req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.RespuestaUsuario))
                return BadRequest("Datos inválidos.");

            var adivinanza = adivinanzas.FirstOrDefault(a => a.Id == req.Id);
            if (adivinanza == null)
                return NotFound();

            bool esCorrecta = adivinanza.Respuesta.Trim().ToLower() == req.RespuestaUsuario.Trim().ToLower();

            return Ok(new AdivinanzaRespuestaResultado
            {
                EsCorrecta = esCorrecta,
                RespuestaCorrecta = adivinanza.Respuesta
            });
        }

    }
}