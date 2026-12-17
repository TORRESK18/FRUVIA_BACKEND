# FRUVIA API — base inicial
.NET 10, SQL Server, Identity, JWT. Abrir Fruvia.Api.csproj en Visual Studio o VS Code. No contiene secretos ni base de datos creada. No compilado en el entorno de entrega.

## PowerShell (desde esta carpeta)
```powershell
dotnet --version
dotnet restore
dotnet user-secrets set 'Jwt:Key' ([Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(48)))
dotnet user-secrets set 'Mail:User' 'TU_CORREO@gmail.com'
dotnet user-secrets set 'Mail:Password' 'CONTRASENA_DE_APLICACION'
dotnet user-secrets set 'Google:ClientId' 'CLIENT_ID'
dotnet user-secrets set 'Apple:ClientId' 'CLIENT_ID'
dotnet tool install --global dotnet-ef --version 10.0.0
dotnet ef database update
dotnet dev-certs https --trust
dotnet run
```
En Windows PowerShell 5.1, si GetBytes estático falla: `$rng=[System.Security.Cryptography.RandomNumberGenerator]::Create(); $bytes=New-Object byte[] 48; $rng.GetBytes($bytes); dotnet user-secrets set 'Jwt:Key' ([Convert]::ToBase64String($bytes)); $rng.Dispose()`.
Ajustar ConnectionStrings:Default mediante user-secrets según instancia SQL Server. Para Gmail activar verificación en dos pasos y generar contraseña de aplicación si la cuenta lo permite. No usar contraseña normal. Apple relay requiere registrar remitente. Swagger: https://localhost:7240/swagger. Para endpoints protegidos enviar Authorization: Bearer TOKEN con cliente HTTP.

## Flujo
Registro sin verificación obligatoria; Gmail opcional para notificaciones (Mail:Enabled=false por defecto). Las cuentas existentes pueden acceder sin confirmar correo.
POST /api/auth/register (fullName,email,phone,password,canBuy,canSell); POST /api/auth/login (email,password). Google/Apple: POST /api/auth/google o apple (idToken,nonce); PUT /api/auth/profile completa datos y perfiles. El nonce recibido debe coincidir con el token, pero falta desafío de servidor de un solo uso para impedir replay; no habilitar acceso externo en producción hasta completarlo. No se vinculan automáticamente cuentas con correo coincidente. Notificación de login registra si SMTP aceptó el mensaje, no garantiza recepción. No hay recuperación de contraseña, refresh tokens ni revocación todavía.

GET /api/products público; POST /api/products publica lote; GET /api/products/mine; PATCH /api/products/{id}/deactivate. GET/POST /api/addresses. POST /api/orders con lines [{productId,kg}], deliveryMode Delivery/Pickup, addressId, paymentMethod Cash/Transfer/Card. Un vendedor por pedido. GET /api/orders/purchases y /sales; GET /api/orders/{id}/events; PATCH /api/orders/{id}/status/Confirmed, Delivered o Cancelled; POST /api/orders/{id}/cash-received registra declaración del vendedor, no verificación bancaria.

## Alcance y decisiones
Precios y kilos se calculan en servidor; reserva inventario al pedir, devuelve al cancelar pendiente. Historial conserva instantánea de calidad, madurez, variedad, defectos, foto, cosecha, precio y dirección. Fechas UTC; frontend convierte a hora local. Comisión 5% ilustrativa y entrega 0 provisional, no tarifas validadas. No se procesan tarjetas ni transferencias. No guardar datos bancarios. Fotos son URLs, falta almacenamiento de archivos. Falta módulo de repartidores, rutas, consolidación, edición de lotes, favoritos persistentes, administración, pruebas automatizadas, migraciones generadas y validación integral. Para producción añadir manejo de concurrencia y reintentos, validación exhaustiva, protección antiabuso por cuenta, outbox de correo, secretos seguros, observabilidad y pruebas de seguridad. 
