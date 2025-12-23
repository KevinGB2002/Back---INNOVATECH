\# Arquitectura de Microservicios



\## Descripción

La aplicación se ha dividido en tres microservicios: Auth Service, Order Service y Payment Service.



\### Servicios:

\- Auth Service: Gestiona la autenticación y autorización de usuarios.

\- Order Service: Maneja la creación y gestión de pedidos.

\- Payment Service: Procesa los pagos y valida las transacciones.



\### Comunicación entre Servicios

\- REST: Los servicios se comunican entre sí mediante API REST.

\- Kafka (opcional): Usado para manejar eventos asincrónicos entre los servicios, como notificaciones.



\### Bases de Datos:

\- MongoDB: Usado para almacenar los datos de los servicios.



\## Diagrama de Arquitectura

Se recomienda utilizar un diagrama de arquitectura que muestre cómo se comunican los servicios, con Kafka como bus de eventos.

