using DataAccessLevel.Context;
using Entities.DBEntities;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogicLevel.Servicios
{
    public class EspecialidadServicio (ControlAsistenciaContext context)
    {
        private readonly ControlAsistenciaContext _context = context;

        public async Task<Response<List<Especialidade>>> GetAllEspecialidadesAsync()
        {
            var respuesta = new Response<List<Especialidade>>();

            try
            {
                var especialidades = await _context.Especialidades.ToListAsync();

                if(especialidades != null && especialidades.Count > 0)
                {
                    respuesta.Ok = true;
                    respuesta.Message = "Especialidades obtenidas correctamente.";
                    respuesta.Data = especialidades;
                }
                else
                {
                    respuesta.Ok = false;
                    respuesta.Message = "No se encontraron especialidades.";
                    respuesta.Data = null;
                }

            }
            catch (Exception ex)
            {
                respuesta.Ok = false;
                respuesta.Message = $"Error al obtener las especialidades en BLL: {ex.Message}";
                respuesta.Data = null;
            }

            return respuesta;
        }

        public async Task<Response<Especialidade>> UpdateEspecialidadAsync(Especialidade esp)
        {
            Response<Especialidade> response = new ();

            try
            {

                var especialidad = await _context.Especialidades
                    .FirstOrDefaultAsync(e => e.IdEspecialidad == esp.IdEspecialidad);

                if(especialidad == null)
                {
                    response.Ok = false;
                    response.Message = "No se ha encontrado una Especialidad con ese ID";

                    return response;
                }

                var existeEspecialida = await _context.Especialidades
                    .AnyAsync(e => e.NombreEspecialidad.Equals(esp.NombreEspecialidad));

                if (existeEspecialida)
                {
                    response.Ok = false;
                    response.Message = "Ya exsite una Especialidad con ese nombre";

                    return response;
                }

                especialidad.NombreEspecialidad = esp.NombreEspecialidad;

                await _context.SaveChangesAsync();

                response.Ok = true;
                response.Message = "Especialidad Actualizada con exito";
                response.Data = especialidad;

            }catch(Exception ex)
            {
                response.Ok = false;
                response.Message = "Error al modificar Especialidad en BLL: " + ex.Message;
            }
            
            return response;
        }

        public async Task<Response<bool>> CrearEspecialidadAsync(Especialidade esp)
        {
            Response<bool> response = new ();

            try
            {

                var existeEspecialidad = await _context.Especialidades
                    .AnyAsync(e => e.NombreEspecialidad == esp.NombreEspecialidad);

                if(existeEspecialidad)
                {
                    response.Ok = false;
                    response.Message = "Ya existe una Especialidad con ese nombre";

                    return response;
                }

                var newEspecialidad = new Especialidade { NombreEspecialidad = esp.NombreEspecialidad };

                _context.Especialidades.Add(newEspecialidad);

                await _context.SaveChangesAsync();

                response.Ok = true;
                response.Message = "Se ha registrado una nueva Especialidad: " + esp.NombreEspecialidad;

            }catch( Exception ex )
            {
                response.Ok = false;
                response.Message = "Error al crear una Especialidad en BLL" + ex.Message;
            }

            return response;
        }
    }
}