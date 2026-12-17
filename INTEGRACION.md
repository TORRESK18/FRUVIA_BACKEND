# FRUVIA — acceso sin verificación de correo

Registro tradicional: POST /api/auth/register devuelve 201; luego iniciar sesión con POST /api/auth/login. Las cuentas existentes con EmailConfirmed=0 pueden iniciar sesión con su contraseña. No se marca el correo como confirmado sin comprobarlo. Se retiraron los endpoints verify y resend y su interfaz. Se conserva la tabla Verifications y la migración inicial para no alterar la base existente. Gmail no es necesario; las notificaciones de acceso están desactivadas por defecto (Mail:Enabled=false), se pueden habilitar con credenciales SMTP válidas. JWT, hash de contraseña, bloqueo y roles se conservan. Google/Apple siguen deshabilitados hasta completar configuración y seguridad. No usar correo no verificado como prueba de identidad.

Backend: dotnet restore; dotnet build; dotnet ef database update; dotnet run --launch-profile Fruvia.Api. Conservar UserSecretsId y JWT existentes. Swagger https://localhost:7240/swagger.
Frontend: npm ci; ionic serve. API https://localhost:7240/api. No se incluye node_modules.

Prueba: iniciar sesión con la cuenta existente, registrar otra cuenta y entrar sin código, publicar y consultar productos, probar pedidos. No se requiere borrar datos. Sin pruebas de compilación completas en este entorno.

Limitaciones previas: pagos bancarios, Google/Apple, mapa real pendientes; sesión en memoria; favoritos locales; comisión 5% y entrega $0 provisionales; un vendedor por pedido.
