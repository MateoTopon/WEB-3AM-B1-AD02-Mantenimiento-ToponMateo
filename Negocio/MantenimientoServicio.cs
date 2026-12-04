using AutoTechMantenimientos3Capas.Datos;
using AutoTechMantenimientos3Capas.Models;

namespace AutoTechMantenimientos3Capas.Negocio
{
    public class MantenimientoServicio
    {
        private readonly MantenimientoRepositorio _repositorio;

        public MantenimientoServicio(MantenimientoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public List<Vehiculo> ListarVehiculos()
        {
            return _repositorio.ListarVehiculos();
        }

        public List<TipoMantenimiento> ListarTipos()
        {
            return _repositorio.ListarTipos();
        }

        public List<Mantenimiento> Listar()
        {
            return _repositorio.Listar();
        }

        public Mantenimiento? Buscar(int id)
        {
            return _repositorio.Buscar(id);
        }

        // Validar antes de guardar
        private void Validar(Mantenimiento mantenimiento)
        {
            if (mantenimiento.IdVehiculo <= 0)
                throw new Exception("Seleccione un vehiculo");

            if (mantenimiento.IdTipoMantenimiento <= 0)
                throw new Exception("Seleccione un tipo de mantenimiento");

            if (mantenimiento.Fecha == null)
                throw new Exception("Ingrese la fecha");

            if (mantenimiento.Hora == null)
                throw new Exception("Ingrese la hora");

            if (mantenimiento.Hora < TimeSpan.Zero ||
                mantenimiento.Hora >= TimeSpan.FromDays(1))
                throw new Exception("Hora incorrecta");

            if (mantenimiento.Kilometraje == null ||
                mantenimiento.Kilometraje < 0)
                throw new Exception("Kilometraje incorrecto");

            if (mantenimiento.Estado != "Pendiente" &&
                mantenimiento.Estado != "En proceso" &&
                mantenimiento.Estado != "Finalizado" &&
                mantenimiento.Estado != "Cancelado")
                throw new Exception("Estado incorrecto");

            if (mantenimiento.Observaciones?.Length > 250)
                throw new Exception("Maximo 250 caracteres");

            // Comprobar que existan en la base de datos
            bool existeVehiculo = _repositorio.ListarVehiculos()
                .Any(v => v.Id == mantenimiento.IdVehiculo);

            if (!existeVehiculo)
                throw new Exception("El vehiculo no existe");

            bool existeTipo = _repositorio.ListarTipos()
                .Any(t => t.Id == mantenimiento.IdTipoMantenimiento);

            if (!existeTipo)
                throw new Exception("El tipo de mantenimiento no existe");
        }

        public bool Guardar(Mantenimiento mantenimiento)
        {
            Validar(mantenimiento);

            if (mantenimiento.Id == 0)
            {
                return _repositorio.Registrar(mantenimiento);
            }
            else
            {
                return _repositorio.Modificar(mantenimiento);
            }
        }

        public bool Eliminar(int id)
        {
            if (id <= 0)
                throw new Exception("Id incorrecto");

            return _repositorio.Eliminar(id);
        }
    }
}