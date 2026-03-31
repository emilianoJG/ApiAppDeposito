using AlphaOmega.Debug;

namespace ApiAppDeposito.Features.Actualizacion.Services
{
    public interface IActualizacionService
    {
        object VerificarActualizacion(string version);
    }
    public class ActualizacionService : IActualizacionService
    {
        private readonly ILogger<ActualizacionService> _logger;
#if DEBUG
        private readonly string _apkPath = @"\\wwwroot\Apk\deposito.app.apk";
#else
         private readonly string _apkPath = @"\\wwwroot\Apk\deposito.app.apk";
#endif
        public ActualizacionService(ILogger<ActualizacionService> logger)
        {
            _logger = logger;
        }

        public object VerificarActualizacion(string version)
        {
            using var apk = new ApkFile(_apkPath);

            string versionServidor = apk.AndroidManifest.VersionName;

            long vCliente = long.Parse(version.Replace("1.0.", ""));
            long vServidor = long.Parse(versionServidor.Replace("1.0.", ""));
            if (vCliente < vServidor)
            {
                return new
                {
                    HayNuevaVersion = true,
                    VersionDisponible = versionServidor,
                    LinkDescarga = "http://192.168.1.1/apk/depositorural.app.apk"
                };
            }

            return new { HayNuevaVersion = false };
        }

    }
}
