using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI_Ajax.Models
{
    public class Adivinanza
    {
        public int Id { get; set; }
        public string Pregunta { get; set; }
        public string Respuesta { get; set; }
    } 
    public class AdivinanzaRespuestaRecibida
    {
        public int Id { get; set; }
        public string RespuestaUsuario { get; set; }
    }

    public class AdivinanzaRespuestaResultado
    {
        public bool EsCorrecta { get; set; }
        public string RespuestaCorrecta { get; set; }
    }
}