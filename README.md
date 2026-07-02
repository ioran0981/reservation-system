# Reservation System — prototipo: cómo evitar el double-booking bajo concurrencia

Este no es un CRUD de reservas. Es un prototipo que documenta cómo resolví un problema
concreto de concurrencia distribuida, con el mismo patrón que uso en producción para un
problema equivalente (selección simultánea de casilleros en un sistema de contests
deportivos), aplicado acá a un dominio genérico —reservar un recurso (ej. una sala) para
un horario— para poder mostrarlo públicamente sin exponer código de cliente.

## El problema

> ¿Cómo garantizás que un recurso no se reserve dos veces cuando llegan dos pedidos por
> un horario superpuesto en el mismo instante?

Es un problema clásico de *race condition* entre "leer disponibilidad" y "confirmar
reserva". Si esas dos operaciones no son atómicas, dos requests concurrentes pueden leer
"disponible" al mismo tiempo y ambas terminar confirmando la misma franja horaria.

## Opciones consideradas

| Opción | Por qué la descarté / elegí |
|---|---|
| **Unique constraint / concurrencia optimista en la tabla** | Simple, pero no alcanza: para poder devolver un error de negocio claro *antes* de intentar escribir, necesito chequear disponibilidad primero — y ahí aparece la ventana de carrera entre el chequeo y el insert. Un unique constraint solo detecta el conflicto después del hecho. |
| **Row lock pesimista en la base** | Funciona, pero ata la garantía de concurrencia a un motor de persistencia específico (no es portable si mañana cambio de SQL Server a Mongo, por ejemplo) y mantiene una transacción de base de datos abierta durante todo el chequeo, lo cual no escala bien bajo carga. |
| **Lock distribuido + estado tipo-actor en Redis (elegida)** | El estado de reservas de un recurso pertenece a un único "actor" lógico por `ResourceId`. Un pedido tiene que adquirir el lock del actor *antes* de poder siquiera leer su estado, así que "chequear disponibilidad" y "confirmar reserva" quedan atómicos por construcción — no por disciplina del código que los llama. Es agnóstico al motor de persistencia (la reserva confirmada se persiste en MongoDB, el lock vive en Redis) y el mismo mecanismo generaliza a cualquier otro problema de "solo una operación a la vez sobre este recurso". |

## La solución

Cada `ResourceId` tiene un `ResourceActor` (implementado en
[`ResourceActor.cs`](src/ReservationSystem.Infrastructure.Redis/ResourceActor.cs)). Para
operar sobre un recurso, primero hay que adquirir su lock distribuido en Redis
(`ActorFactory.GetActor<IResourceActor>(resourceId)` en
[`ActorFactory.cs`](src/ReservationSystem.Infrastructure.Redis/ActorFactory.cs)) — recién
ahí se carga el estado (`OnActivateAsync`), se puede llamar `TryReserve`, y al liberar el
lock (`Dispose`) se usa un script Lua que solo borra el lock si todavía tiene el valor que
yo puse (evita liberar por error el lock de otro proceso si el mío expiró por TTL y
alguien más ya lo tomó).

```mermaid
sequenceDiagram
    participant A as Request A (customer-1)
    participant B as Request B (customer-2)
    participant R as Redis (lock del ResourceActor)
    participant M as MongoDB (reservas confirmadas)

    par Llegan casi al mismo tiempo
        A->>R: SET lock:actor:IResourceActor:{resourceId} NX
        B->>R: SET lock:actor:IResourceActor:{resourceId} NX
    end
    R-->>A: OK (lock adquirido)
    R-->>B: null (lock ya tomado)
    Note over B: B falla inmediato con ActorLockException -> 403 "Resource busy"
    A->>A: TryReserve(slot) - chequea overlap contra el estado del actor
    A->>M: Persistir Reservation (si no hubo overlap)
    A->>R: Release lock (script Lua "borrar solo si el valor coincide")
```

Si en cambio las dos requests llegan en momentos distintos (una después de que la otra ya
liberó el lock), la primera reserva ya está en el estado del actor, así que `TryReserve`
detecta el overlap y la segunda request recibe un 403 `BusinessRuleError` — "Time slot
unavailable" en vez de "Resource busy". Los dos caminos de rechazo son el mismo tipo de
error para el cliente HTTP, pero por razones distintas (ver
[`ConcurrentReservationTests.cs`](tests/ReservationSystem.IntegrationTests/ConcurrentReservationTests.cs)).

## Qué prueba esto

El test
[`Only_One_Of_Ten_Concurrent_Requests_For_The_Same_Slot_Succeeds`](tests/ReservationSystem.IntegrationTests/ConcurrentReservationTests.cs)
dispara 10 requests `CreateReservation` en paralelo, para el mismo recurso y el mismo
horario, contra **Redis y MongoDB reales** levantados con Testcontainers (nada mockeado en
este camino). Verifica:

- Exactamente 1 de las 10 termina en éxito.
- Las otras 9 terminan en `BusinessRuleError` (por lock perdido o por overlap detectado,
  según el timing exacto de la carrera).
- El repositorio de MongoDB queda con exactamente **una** reserva activa para ese recurso
  — no es solo que "el código no explotó", es que el estado final persistido es correcto.

Dos tests complementarios prueban las otras dos mitades del mecanismo por separado:
`Second_Overlapping_Reservation_Is_Rejected_Once_The_First_Has_Completed` prueba el chequeo
de overlap en sí (sin concurrencia de por medio), y
`Cancelling_A_Reservation_Frees_The_Slot_For_A_New_One` prueba que cancelar libera
correctamente el estado del actor para una reserva nueva.

## Qué haría distinto a escala

- **Redis como punto único de falla para el lock**: si esa instancia cae, nadie puede
  reservar nada (fail-closed, no fail-open — preferible para no vender el mismo asiento
  dos veces, pero sigue siendo un SPOF). A escala real, usaría Redis Cluster o el algoritmo
  Redlock sobre múltiples instancias independientes.
- **TTL del lock fijo en 5 minutos**: es un balance entre "no dejar un lock huérfano para
  siempre si el proceso que lo tomó muere" y "no cortar una operación legítima que tarda
  más de lo esperado". Con tráfico real, mediría la latencia p99 real de `CreateReservation`
  y ajustaría el TTL con margen, en vez de un número fijo elegido a mano.
- **No hay reintentos con backoff** cuando falla la adquisición del lock — hoy el cliente
  recibe un 403 inmediato y decide si reintenta. Para una UX mejor bajo alta contención,
  agregaría un reintento acotado (2-3 intentos con backoff corto) antes de devolver el
  error, en vez de fallar al primer intento.
- **Un actor por recurso completo**, no por franja horaria — para un recurso con muchísimas
  reservas simultáneas en horarios distintos, esto serializa más de lo estrictamente
  necesario (dos reservas en horarios que ni se tocan igual compiten por el mismo lock). Lo
  aceptable para este prototipo se volvería un cuello de botella real con suficiente
  volumen; ahí particionaría el lock por recurso+día, no por recurso entero.

## Cómo correrlo

```bash
# 1. Infra local (Mongo + Redis)
docker compose up -d

# 2. Tests que no necesitan Docker
dotnet test tests/ReservationSystem.Domain.UnitTests/ReservationSystem.Domain.UnitTests.csproj
dotnet test tests/ReservationSystem.Application.UnitTests/ReservationSystem.Application.UnitTests.csproj

# 3. Tests de integración (el test de concurrencia vive acá)
dotnet test tests/ReservationSystem.IntegrationTests/ReservationSystem.IntegrationTests.csproj \
  --settings tests/integration.runsettings

# 4. Levantar la API y probarla a mano
dotnet run --project src/ReservationSystem.Host
# -> http://localhost:5299/swagger
```

Endpoints: `POST /reservations`, `DELETE /reservations/{id}`, `GET
/resources/{id}/availability`.

## Arquitectura

Clean Architecture con Autofac reemplazado por extension methods planos sobre
`IServiceCollection` (mismo estilo que uso en los backends de producción con los que
trabajo):

```
SharedKernel.Domain / SharedKernel.Application   Entity, AggregateRoot, ValueObject,
                                                  Result<T,E>, AppError, AppServiceBase
ReservationSystem.Domain                         Aggregate Reservation, TimeSlot,
                                                  ResourceId/ReservationId, excepciones
ReservationSystem.Application.Contracts          *AppServiceBase abstractos, DTOs,
                                                  IActorFactory / IResourceActor
ReservationSystem.Application                    Los 3 casos de uso concretos
ReservationSystem.Infrastructure.Redis           ActorBase, ActorFactory, ResourceActor
ReservationSystem.Infrastructure.MongoDb         Repositorio + serializers BSON custom
ReservationSystem.WebApi / .Host                 Controllers, mapeo de errores a
                                                  ProblemDetails, composition root
```

Stack: .NET 10, MongoDB, Redis, xUnit + NSubstitute (unit), Testcontainers (integración).
