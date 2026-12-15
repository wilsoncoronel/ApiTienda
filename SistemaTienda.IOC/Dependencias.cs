using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SistemaTienda.BLL.Servicios;
using SistemaTienda.BLL.Servicios.Contrato;
using SistemaTienda.DAL.DBContext;
using SistemaTienda.DAL.Repositorios;
using SistemaTienda.DAL.Repositorios.Contrato;
using SistemaTienda.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaTienda.IOC
{
    public static class Dependencias
    {
        public static void InyectarDependecias(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<TiendaDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            }); 
            services.AddTransient(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddTransient<IMapeos, Mapeos>();
            services.AddTransient<IMapeoPersona, MapeoPersona>();
            services.AddTransient<ILogginService, LogginService>();
            services.AddTransient<IInventarioService, InventarioService>();
            services.AddSingleton(TimeProvider.System);
            services.AddTransient<IAlertasInventarioRepository, AlertasInventarioRepository>();
            services.AddTransient<IAlertasInventarioService, AlertasInventarioService>();
            services.AddTransient<IAjusteInventarioService, AjusteInventarioService>();
            services.AddTransient<ITipoArticuloService, TipoArticuloService>();
            services.AddTransient<IImpuestoArticuloService, ImpuestoArticuloService>();
            services.AddTransient<IPorcentajeGananciaService, PorcentajeGananciaService>();
            services.AddTransient<IUsuarioService, UsuarioService>();
            services.AddTransient<IMarcaService, MarcaService>();
            services.AddTransient<ITransaccionInventarioService, TransaccionInventarioService>();
            services.AddTransient<IArticuloService, ArticuloService>();
            services.AddTransient<IProveedorService, ProveedorService>();
            services.AddTransient<IMenuService, MenuService>();
            services.AddTransient<ICompraServicio, CompraService>();
            services.AddTransient<IVentaService, VentaService>();
             services.AddTransient<IPagoVentaService, PagoVentaService>();
            services.AddTransient<IDevolucionCompraService, DevolucionCompraService>();
            services.AddTransient<ICreditoProveedorService, CreditoProveedorService>();
            services.AddTransient<IMapeoDevolucionCompra, MapeoDevolucionCompra>();
            services.AddTransient<IClienteService, ClienteService>();
            services.AddTransient<IUnidadMedidaService, UnidadMedidaService>();
            services.AddTransient<IPersonaService, PersonaService>();
            services.AddTransient<ISistemaService, SistemaService>();
            services.AddTransient<IMapeosSistemas, MapeosSistemas>();
        }
    }
}
