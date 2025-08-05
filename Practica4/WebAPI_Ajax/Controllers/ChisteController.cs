using System;
using System.Collections.Generic;
using System.Web.Http;
using WebAPI_Ajax.Models;

namespace WebAPI_Ajax.Controllers
{
    public class ChisteController : ApiController
    {
        private static List<Chiste> chistes = new List<Chiste>
        {
            new Chiste { Id = 1, Texto = "¿Por qué el libro de matemáticas está triste? Porque tiene muchos problemas." },
            new Chiste { Id = 2, Texto = "¿Cuál es el animal más antiguo? La cebra, porque está en blanco y negro." },
            new Chiste { Id = 3, Texto = "¿Qué le dijo un pez a otro pez? Nada, nada." }
        };

        Random rnd = new Random();

        [HttpGet]
        [Route("api/chiste/obteneraleatoria")]
        public IHttpActionResult GetRandom()
        {
            var random = new Random();
            int index = random.Next(chistes.Count);
            return Ok(chistes[index]);
        }
    }
}