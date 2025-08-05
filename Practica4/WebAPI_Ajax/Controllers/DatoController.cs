using System.Collections.Generic;
using System.Web.Http;
using WebAPI_Ajax.Models;

namespace WebAPI_Ajax.Controllers
{
    public class DatoController : ApiController
    {
        static List<Dato> datos = new List<Dato>
        {
            new Dato { Id = 1, Texto = "Los cocodrilos no pueden sacar la lengua." },
            new Dato { Id = 2, Texto = "La miel nunca se echa a perder." },
            new Dato { Id = 3, Texto = "El corazón de un camarón está en su cabeza." }
        };

        [HttpGet]
        [Route("api/dato/obteneraleatorio")]
        public IHttpActionResult GetRandom()
        {
            var random = new System.Random();
            int index = random.Next(datos.Count);
            return Ok(datos[index]);
        }
    }
}