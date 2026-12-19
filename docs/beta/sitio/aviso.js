import aviso from "../privacidad.html";

const ruta = "/de-patio-en-patio/privacidad";

export default {
  fetch(request) {
    const url = new URL(request.url);
    // Conservar la respuesta del dominio de origen para otros sufijos de la ruta.
    if (url.hostname !== "bandsoft.dev" || (url.pathname !== ruta && url.pathname !== ruta + "/")) {
      return fetch(request);
    }
    if (request.method !== "GET" && request.method !== "HEAD") {
      return new Response(null, {status: 405, headers: {Allow: "GET, HEAD"}});
    }
    if (url.protocol === "http:") return Response.redirect("https://bandsoft.dev" + ruta, 308);
    return new Response(request.method === "HEAD" ? null : aviso, {
      headers: {
        "Content-Type": "text/html; charset=utf-8",
        "Cache-Control": "public, max-age=300, no-transform",
        "Content-Security-Policy": "default-src 'none'; style-src 'unsafe-inline'; base-uri 'none'; form-action 'none'; frame-ancestors 'none'",
        "Referrer-Policy": "no-referrer",
        "X-Content-Type-Options": "nosniff"
      }
    });
  }
};
