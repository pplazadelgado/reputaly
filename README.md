Reputaly es una plataforma SaaS multitenant para la gestión y respuesta automática de reseñas de Google Business Profile mediante Inteligencia Artificial. Está orientada al mercado español (clínicas, dentistas, talleres, inmobiliarias, franquicias y negocios con volumen de reseñas), permitiendo a cada negocio automatizar la monitorización y respuesta a sus reseñas según reglas y umbrales configurables.

¿Qué hace Reputaly?
Monitoriza las reseñas entrantes de Google Business Profile de cada tenant (negocio).
Analiza tono, sentimiento, idioma y sector de cada reseña.
Responde automáticamente mediante IA cuando la reseña cumple los umbrales configurados por el tenant.
Escala al equipo del negocio cuando la reseña no cumple las condiciones de auto-respuesta (por reglas duras, decisión de la IA, o límites del plan contratado).
Stack tecnológico
Área	Tecnología
Backend	ASP.NET Core .NET 8, Vertical Slice Architecture
ORM	Entity Framework Core (Code First)
Base de datos	PostgreSQL (Neon)
Frontend	React 18 + TypeScript + Vite, CSS Modules
Autenticación	Clerk (Organizations para multitenancy)
IA	Claude API (Anthropic)
Pagos	Stripe (suscripciones recurrentes)
Email transaccional	Resend
Despliegue	Render (backend Web Service + frontend Static Site)
CI/CD	GitHub Actions (con path filters para monorepo)
Arquitectura
Monorepo: reputaly/ contiene reputaly.api/ (backend) y reputaly.web/ (frontend).
Backend: Vertical Slice Architecture — un controlador por endpoint, organizados en Features/, cada uno inyectando AppDbContext e ITenantContext.
Multitenancy: gestionada a través de Clerk Organizations, con el claim org_role del JWT para autorización de administradores.
IA: motor de decisión (ReviewDecisionEngine) que combina reglas duras por sector con la Claude API para decidir si auto-responder o escalar.
Planes y precios
Plan	Precio	Ubicaciones	Respuestas IA/mes
Free	0€/mes	1	Sin respuestas IA
Starter	29€/mes	1	100
Pro	79€/mes	Ilimitadas	Ilimitadas
Estado del proyecto
✅ Fase 1 — Autenticación, multitenancy y panel base
✅ Fase 2 — Monitorización de reseñas y motor de IA
✅ Fase 3 — Suscripciones Stripe y notificaciones por email
✅ Fase 4 — Gestión de equipo, analytics y despliegue a producción

Actualmente desplegado en Render (backend + frontend) con CI/CD vía GitHub Actions.

Roadmap
Conectar las plantillas por sector (VerticalTemplates) al motor de decisión de IA para que el sector configurado influya realmente en las respuestas automáticas.
Completar el selector de sector vertical en la pestaña General de Ajustes.
Aprobación de la API de Google Business Profile (actualmente en revisión de cuota).
Compra de dominio propio y lanzamiento de landing page.
