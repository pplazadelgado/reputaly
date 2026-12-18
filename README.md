# Reputaly

Plataforma SaaS multiempresa que monitoriza las reseñas de Google Business Profile de cada negocio y las responde con IA, con aprobación humana cuando la reseña lo requiere.

Pensada para el mercado español: clínicas, dentistas, talleres, inmobiliarias, franquicias y cualquier negocio con volumen de reseñas.

![Panel principal](docs/capturas/panel.png)

## Qué hace

- **Monitoriza** las reseñas nuevas de cada negocio (tenant) en Google Business Profile.
- **Analiza** tono, sentimiento, idioma y sector de cada reseña.
- **Responde automáticamente** con IA cuando la reseña cumple los umbrales que configura el negocio.
- **Escala al equipo** cuando no los cumple: por reglas fijas del sector, por decisión de la IA o por los límites del plan contratado.

| Bandeja de reseñas | Ajustes de respuesta automática |
| --- | --- |
| ![Bandeja de reseñas](docs/capturas/resenas.png) | ![Ajustes](docs/capturas/ajustes.png) |

## Tecnología

| Área | Tecnología |
| --- | --- |
| Backend | ASP.NET Core (.NET 8), Vertical Slice Architecture |
| Base de datos | PostgreSQL (Neon) con Entity Framework Core (Code First) |
| Frontend | React 18 + TypeScript + Vite, CSS Modules |
| Autenticación y multiempresa | Clerk (Organizations) |
| IA | API de Claude (Anthropic) |
| Pagos | Stripe (suscripciones recurrentes y webhooks) |
| Email transaccional | Resend |
| Despliegue | Render (API en Docker y frontend estático) con GitHub Actions |

## Arquitectura

- **Monorepo:** `Reputaly.Api/` (backend) y `reputaly-web/` (frontend).
- **Vertical Slice Architecture:** cada funcionalidad vive en su carpeta dentro de `Reputaly.Api/Features/` (Reviews, Billing, Settings, Analytics…), con un controlador por endpoint.
- **Multiempresa:** cada petición se asocia a su negocio a partir de la organización de Clerk del usuario. Los administradores se autorizan con el claim `org_role` del JWT.
- **Motor de decisión:** `ReviewDecisionEngine` combina reglas fijas por sector con la API de Claude para decidir si responder automáticamente o escalar.
- **Seguridad:** los tokens OAuth de Google se guardan cifrados con Data Protection de ASP.NET Core.

## Planes

| Plan | Precio | Ubicaciones | Respuestas IA/mes |
| --- | --- | --- | --- |
| Free | 0 €/mes | 1 | Sin respuestas IA |
| Starter | 29 €/mes | 1 | 100 |
| Pro | 79 €/mes | Ilimitadas | Ilimitadas |

## Estado del proyecto

- ✅ Fase 1: autenticación, multiempresa y panel base
- ✅ Fase 2: monitorización de reseñas y motor de IA
- ✅ Fase 3: suscripciones con Stripe y notificaciones por email
- ✅ Fase 4: gestión de equipo, analítica y despliegue en Render

**Pendiente:**

- Aprobación de cuota de la API de Google Business Profile (en revisión por Google). Hasta entonces, la conexión con reseñas reales está limitada.
- Conectar las plantillas por sector (`VerticalTemplates`) al motor de decisión, para que el sector configurado influya en las respuestas.
- Completar el selector de sector en la pestaña General de Ajustes.
- Dominio propio y landing page.

## Ejecutar en local

### Requisitos

- .NET 8 SDK
- Node.js 20 o superior
- Una base de datos PostgreSQL y cuentas de desarrollo de Clerk, Stripe, Anthropic, Resend y Google Cloud (OAuth)

### Backend

Los secretos no se guardan en el repositorio. Desde la carpeta `Reputaly.Api`, configúralos con `dotnet user-secrets`:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=tu_host;Database=tu_bd;Username=tu_usuario;Password=tu_password;SSL Mode=Require"
dotnet user-secrets set "Anthropic:ApiKey" "tu_clave"
dotnet user-secrets set "Anthropic:Model" "modelo_de_claude"
dotnet user-secrets set "Stripe:SecretKey" "sk_test_..."
dotnet user-secrets set "Stripe:WebhookSecret" "whsec_..."
dotnet user-secrets set "Resend:ApiKey" "tu_clave"
dotnet user-secrets set "GoogleOAuth:ClientId" "tu_client_id"
dotnet user-secrets set "GoogleOAuth:ClientSecret" "tu_client_secret"
dotnet user-secrets set "GoogleOAuth:RedirectUri" "https://localhost:XXXX/oauth/callback"
dotnet user-secrets set "Frontend:BaseUrl" "http://localhost:5173"
```

Después aplica las migraciones y arranca la API:

```powershell
dotnet ef database update
dotnet run
```

### Frontend

Crea `reputaly-web/.env.local` con:

```
VITE_API_URL=https://localhost:XXXX
VITE_CLERK_PUBLISHABLE_KEY=pk_test_...
```

Y arranca:

```powershell
cd reputaly-web
npm install
npm run dev
```
