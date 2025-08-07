# Centro de Entretenimiento - Web API con AJAX

## 📝 Descripción del Proyecto

Esta aplicación web consume una Web API desarrollada en ASP.NET que proporciona contenido de entretenimiento (chistes, datos curiosos y adivinanzas) utilizando tecnología AJAX para una experiencia de usuario dinámica y sin recargas de página.

## 🎯 Funcionalidades Implementadas

### ✅ Web API Endpoints (100% Completos)

1. **Chistes (GET)** - `/api/chiste/obteneraleatoria`
   - Devuelve chistes diferentes cada vez que se llama
   - Mínimo 3 chistes diferentes disponibles

2. **Datos Curiosos (GET)** - `/api/dato/obteneraleatorio`  
   - Devuelve datos curiosos diferentes cada vez que se llama
   - Mínimo 3 datos diferentes disponibles

3. **Adivinanzas (GET)** - `/api/adivinanza/obteneraleatoria`
   - Devuelve una adivinanza aleatoria (solo pregunta e ID)

4. **Verificar Adivinanza (POST)** - `/api/adivinanza/verificarrespuesta`
   - Recibe respuesta del usuario y devuelve si es correcta o incorrecta
   - Si es incorrecta, muestra la respuesta correcta

### ✅ Aplicación Web Cliente

5. **Interfaz Web Responsiva**
   - Consume la Web API mediante AJAX
   - Diseño atractivo basado en Bootstrap
   - Estilo similar al de la PracticaProgramada3
   - Funcionalidades dinámicas sin recarga de página

## 🚀 Características Técnicas

- **Framework Backend**: ASP.NET Web API
- **Frontend**: ASP.NET MVC con jQuery/AJAX
- **Estilo**: Bootstrap 5 con CSS personalizado
- **Arquitectura**: API-Client separados
- **Tecnología AJAX**: Llamadas asíncronas para mejor UX

## 🎨 Diseño de la Interfaz

- **Navbar responsiva** con navegación clara
- **Jumbotron atractivo** con gradiente de colores
- **Cards interactivos** con efectos hover
- **Botones con animaciones** y estados de loading
- **Alerts dinámicos** para mostrar resultados
- **Diseño responsive** para dispositivos móviles

## 💻 Cómo Usar la Aplicación

1. **Ejecutar el proyecto** desde Visual Studio
2. **Navegar a la página principal** donde verás tres secciones:
   - 😂 **Chistes**: Haz clic para obtener chistes aleatorios
   - 🤓 **Datos Curiosos**: Obtén datos interesantes
   - 🧩 **Adivinanzas**: Resuelve adivinanzas interactivas

3. **Para las adivinanzas**:
   - Lee la pregunta
   - Escribe tu respuesta en el campo de texto
   - Haz clic en "Verificar Respuesta" o presiona Enter
   - Ve el resultado (correcto/incorrecto con respuesta)

## 📋 Contenido Disponible

### Chistes (3 disponibles)
- Chiste sobre libros de matemáticas
- Chiste sobre animales antiguos
- Chiste de peces

### Datos Curiosos (3 disponibles)  
- Sobre cocodrilos
- Sobre la miel
- Sobre camarones

### Adivinanzas (3 disponibles)
- La pera
- El plátano  
- El murciélago

## 🔧 Estructura del Proyecto

```
Practica4/
├── WebAPI_Ajax/
│   ├── Controllers/
│   │   ├── ChisteController.cs
│   │   ├── DatoController.cs
│   │   └── AdivinanzaController.cs
│   ├── Models/
│   │   ├── Chiste.cs
│   │   ├── Dato.cs
│   │   └── Adivinanza.cs
│   ├── Views/
│   │   ├── Home/Index.cshtml
│   │   └── Shared/_Layout.cshtml
│   ├── Scripts/
│   │   └── app.js (AJAX Logic)
│   └── Content/
│       └── Site.css (Estilos personalizados)
```

## ⚡ Funciones JavaScript Principales

- **Llamadas AJAX** para consumir la API
- **Estados de loading** en botones
- **Manejo de errores** con alertas
- **Animaciones CSS** para mejor UX
- **Carga automática** de contenido inicial
- **Validación de formularios** para adivinanzas

## 🌟 Características Especiales

- **Carga automática**: Al cargar la página, se muestran ejemplos de cada tipo de contenido
- **Efectos visuales**: Transiciones suaves y animaciones CSS
- **Responsive design**: Se adapta a diferentes tamaños de pantalla
- **Estados interactivos**: Loading, hover, focus en elementos
- **Manejo de errores**: Alertas informativas si falla la API

## 📚 Tecnologías Utilizadas

- ASP.NET Framework 4.8.1
- ASP.NET Web API
- ASP.NET MVC
- jQuery 3.7.0
- Bootstrap 5
- CSS3 con animaciones
- JavaScript ES6

---

**Desarrollado para SC-601 Práctica Programada 4**  
*Centro de Entretenimiento - Una experiencia web interactiva*
