import java.io.OutputStream;
import java.nio.file.Path;
import java.security.MessageDigest;
import java.security.cert.X509Certificate;
import java.util.HexFormat;
import java.util.jar.JarFile;
import java.util.Locale;

// El JDK comprueba la firma al leer la entrada completa. Exigir el mismo
// certificado de carga en todos los archivos, incluidos los de recursos.
class ValidarFirma {
    public static void main(String[] args) throws Exception {
        int archivos = 0;
        try (var jar = new JarFile(Path.of(args[0]).toFile(), true)) {
            var entradas = jar.entries();
            while (entradas.hasMoreElements()) {
                var e = entradas.nextElement();
                String ruta = e.getName().toUpperCase(Locale.ROOT);
                if (e.isDirectory() || ruta.matches("META-INF/(MANIFEST[.]MF|[^/]+[.](RSA|EC|DSA|SF))")) continue;
                try (var entrada = jar.getInputStream(e)) { entrada.transferTo(OutputStream.nullOutputStream()); }
                var firmas = e.getCodeSigners();
                if (firmas == null || firmas.length != 1) throw new SecurityException(e.getName());
                var certificado = (X509Certificate) firmas[0].getSignerCertPath().getCertificates().get(0);
                certificado.checkValidity();
                String titular = certificado.getSubjectX500Principal().getName().toLowerCase(Locale.ROOT);
                String huella = HexFormat.of().formatHex(MessageDigest.getInstance("SHA-256").digest(certificado.getEncoded()));
                if (titular.contains("android debug") || !huella.equalsIgnoreCase(args[1]))
                    throw new SecurityException("Certificado inesperado o de depuracion");
                archivos++;
            }
        }
        if (archivos == 0) throw new SecurityException("Paquete vacio");
        System.out.println("Firma de carga comprobada en " + archivos + " archivos");
    }
}
