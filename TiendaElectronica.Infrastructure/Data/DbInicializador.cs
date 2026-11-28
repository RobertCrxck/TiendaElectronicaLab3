using TiendaElectronica.Domain.Entities;
using TiendaElectronica.Infrastructure.Security;
namespace TiendaElectronica.Infrastructure.Data;

public static class DbInicializador
{
    public static void Inicializar()
    {
        using var db = DbContextFactory.Crear();
        db.Database.EnsureCreated();

        if (!db.Usuarios.Any())
        {
            db.Usuarios.Add(new Usuario
            {
                NombreUsuario = "admin",
                Contrasena = Seguridad.Hash("admin123"),
                NombreCompleto = "Administrador del sistema",
                Rol = "Administrador"
            });
        }

        if (!db.Categorias.Any())
        {
            db.Categorias.AddRange(
                new Categoria { Nombre = "Celulares", Descripcion = "Teléfonos inteligentes" },
                new Categoria { Nombre = "Laptops", Descripcion = "Computadoras portátiles" },
                new Categoria { Nombre = "Audio", Descripcion = "Audífonos y bocinas" });
        }

        if (!db.Marcas.Any())
        {
            db.Marcas.AddRange(
                new Marca { Nombre = "Samsung", PaisOrigen = "Corea del Sur" },
                new Marca { Nombre = "Apple", PaisOrigen = "Estados Unidos" },
                new Marca { Nombre = "Sony", PaisOrigen = "Japón" },
                new Marca { Nombre = "HP", PaisOrigen = "Estados Unidos" });
        }

        db.SaveChanges();
    }
}
