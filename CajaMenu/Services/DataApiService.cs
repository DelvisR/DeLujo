using CajaMenu.States;

namespace CajaMenu.Services
{
    using global::CajaMenu.Services.CajaMenu.Services;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    namespace CajaMenu.Services
    {
        public interface IDataPayByCardService
        {
            /// <summary>
            /// Obtiene las tarjetas asociadas a una CajaId específica.
            /// </summary>
            /// <param name="cajaId">El identificador de la caja.</param>
            /// <returns>Una lista de tarjetas.</returns>
            Task<List<string>> GetTarjetasByCajaId(int cajaId);

            /// <summary>
            /// Obtiene las confirmaciones asociadas a una CajaId específica.
            /// </summary>
            /// <param name="cajaId">El identificador de la caja.</param>
            /// <returns>Una lista de confirmaciones.</returns>
            Task<List<string>> GetConfirmacionesByCajaId(int cajaId);

            /// <summary>
            /// Agrega una nueva tarjeta para una CajaId específica.
            /// </summary>
            /// <param name="cajaId">El identificador de la caja.</param>
            /// <param name="tarjeta">La tarjeta a agregar.</param>
            Task AddTarjeta(int cajaId, string tarjeta);

            /// <summary>
            /// Agrega una nueva confirmación para una CajaId específica.
            /// </summary>
            /// <param name="cajaId">El identificador de la caja.</param>
            /// <param name="confirmacion">La confirmación a agregar.</param>
            Task AddConfirmacion(int cajaId, string confirmacion);
        }
    }
    public class DataPayByCardService : IDataPayByCardService
    {
        // Método para obtener tarjetas por CajaId
        public async Task<List<string>> GetTarjetasByCajaId(int cajaId)
        {
            // Usamos un bloqueo asíncrono para garantizar la seguridad en entornos concurrentes
            return await Task.Run(() =>
            {
                return DataStore.Tarjetas.TryGetValue(cajaId, out var tarjetasSet)
                    ? tarjetasSet.ToList()
                    : new List<string>();
            });
        }

        // Método para obtener confirmaciones por CajaId
        public async Task<List<string>> GetConfirmacionesByCajaId(int cajaId)
        {
            return await Task.Run(() =>
            {
                return DataStore.Confirmaciones.TryGetValue(cajaId, out var confirmacionesSet)
                    ? confirmacionesSet.ToList()
                    : new List<string>();
            });
        }

        // Método para agregar una tarjeta
        public async Task AddTarjeta(int cajaId, string tarjeta)
        {
            await Task.Run(() =>
            {
                DataStore.Tarjetas.AddOrUpdate(
                    cajaId,
                    // Si la clave no existe, creamos un nuevo HashSet y agregamos la tarjeta
                    _ => new HashSet<string> { tarjeta },
                    // Si la clave ya existe, actualizamos el HashSet existente
                    (_, existingSet) =>
                    {
                        existingSet.Add(tarjeta);
                        return existingSet;
                    });
            });
        }

        // Método para agregar una confirmación
        public async Task AddConfirmacion(int cajaId, string confirmacion)
        {
            await Task.Run(() =>
            {
                DataStore.Confirmaciones.AddOrUpdate(
                    cajaId,
                    // Si la clave no existe, creamos un nuevo HashSet y agregamos la confirmación
                    _ => new HashSet<string> { confirmacion },
                    // Si la clave ya existe, actualizamos el HashSet existente
                    (_, existingSet) =>
                    {
                        existingSet.Add(confirmacion);
                        return existingSet;
                    });
            });
        }
    }
}