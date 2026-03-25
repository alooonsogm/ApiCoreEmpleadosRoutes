using ApiCoreEmpleadosRoutes.Data;
using NugetApiModels.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiCoreEmpleadosRoutes.Repositories
{
    public class RepositoryEmpleado
    {
        private EmpleadoContext context;

        public RepositoryEmpleado(EmpleadoContext context)
        {
            this.context = context;
        }

        public async Task<List<Empleado>> GetEmpleadoAsync()
        {
            return await context.Empleado.ToListAsync();
        }

        public async Task<Empleado> FindEmpleadoAsync(int id)
        {
            return await context.Empleado.FirstOrDefaultAsync(x => x.IdEmpleado == id);
        }

        public async Task<List<string>> GetOficiosAsync()
        {
            var consulta = (from datos in context.Empleado select datos.Oficio).Distinct();
            return await consulta.ToListAsync();
        }

        public async Task<List<Empleado>> GetEmpleadosOficioAsync(string oficio)
        {
            return await context.Empleado.Where(x => x.Oficio == oficio).ToListAsync();
        }

        public async Task<List<Empleado>> GetEmpleadoSalarioDepartamento(int salario, int departamento)
        {
            return await context.Empleado.Where(x => x.Salario >= salario && x.IdDepartamento == departamento).ToListAsync();
        }
    }
}
