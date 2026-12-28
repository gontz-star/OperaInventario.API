\# OperaInventario.API



API REST desarrollada con ASP.NET Core, Entity Framework Core y SQL Server para la gestión de inventario, categorías, proveedores y control de movimientos de stock.



\## Tecnologías utilizadas

\- \*\*Lenguaje / Framework:\*\* C# / ASP.NET Core Web API (.NET)

\- \*\*ORM:\*\* Entity Framework Core

\- \*\*Base de datos:\*\* Microsoft SQL Server

\- \*\*Documentación de endpoints:\*\* Scalar / OpenAPI



\## Modelo de datos (`OperaInventarioSQL`)

La base de datos está compuesta por cuatro tablas principales:

\- \*\*Categorias:\*\* clasificación de los productos.

\- \*\*Proveedores:\*\* datos de los proveedores asociados.

\- \*\*Productos:\*\* catálogo con código SKU, precio unitario, stock actual, stock mínimo y relaciones con categoría y proveedor.

\- \*\*MovimientosStock:\*\* historial de entradas y salidas que impacta sobre el stock de cada producto.



\## Funcionalidades principales

\- Operaciones CRUD completas (asíncronas) para `Categorias`, `Proveedores` y `Productos`.

\- Registro de `MovimientosStock` con actualización automática de `StockActual` y validación para impedir stock negativo.

\- Validación de códigos de respuesta HTTP (`200 OK`, `201 Created`, `204 No Content`, `400 Bad Request`, `404 Not Found`).



\## Endpoints disponibles



| Recurso | Método | Ruta | Descripción |

| :--- | :---: | :--- | :--- |

| \*\*Productos\*\* | `GET` | `/api/Productos` | Lista todos los productos |

| | `GET` | `/api/Productos/{id}` | Obtiene un producto por ID |

| | `POST` | `/api/Productos` | Crea un nuevo producto |

| | `PUT` | `/api/Productos/{id}` | Actualiza un producto existente |

| | `DELETE` | `/api/Productos/{id}` | Elimina un producto |

| \*\*Categorías\*\* | `GET / POST / PUT / DELETE` | `/api/Categorias` | CRUD completo de categorías |

| \*\*Proveedores\*\* | `GET / POST / PUT / DELETE` | `/api/Proveedores` | CRUD completo de proveedores |

| \*\*Movimientos\*\* | `GET / POST` | `/api/MovimientosStock` | Consulta el historial y registra entradas/salidas |



\## Cómo ejecutar el proyecto localmente



1\. \*\*Clonar el repositorio:\*\*

&#x20;  ```bash

&#x20;  git clone \[https://github.com/TU-USUARIO/OperaInventario.API.git](https://github.com/TU-USUARIO/OperaInventario.API.git)

&#x20;  cd OperaInventario.API

