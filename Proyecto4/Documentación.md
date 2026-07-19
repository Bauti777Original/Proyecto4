markdown#

Elaborado por: Bautista Beltran
Fecha de entrega: 19/7/2026


Documentación del Proyecto: Registro de Temperaturas Semanales

## Descripción del Problema

Este programa registra de forma consecutiva las temperaturas máximas (valores decimales, positivos o negativos) de una estación meteorológica durante 7 días. El sistema valida las entradas, procesa la información mediante estructuras cíclicas y arreglos, y genera un resumen estadístico semanal exacto.

## Estructura de Datos Utilizada
- `temperaturas`: Arreglo unidimensional de tipo `double` y tamaño estático de 7 posiciones para almacenar de forma persistente cada lectura del usuario.

## Lógica y Algoritmos Aplicados
1. **Validación:** Uso de `double.TryParse` combinado con un bucle `while` para rechazar cadenas de texto vacías, letras o formatos incorrectos de número, garantizando que el programa no se detenga por un error en tiempo de ejecución.
2. **Búsqueda de Extremos:** Algoritmo clásico de comparación indexada para determinar el elemento mayor (`maxTemp`) y el menor (`minTemp`) dentro del vector.
3. **Cálculo de Promedio y Filtros:** Sumatoria acumulada dividida por el tamaño del arreglo. Posteriormente, se realiza una segunda pasada sobre el vector para clasificar cuantitativamente los días respecto a la media obtenida.

## Buenas Prácticas e Identación
- Código libre de librerías innecesarias (conteo y búsqueda manual sobre arreglos).
- Comentarios concisos explicando cada bloque funcional del flujo.
- Formateo de salida estricto (`"0.0"` y `"0.00"`) para asegurar la presentación idéntica a la plantilla de diseño solicitada.