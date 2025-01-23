using Microsoft.EntityFrameworkCore;

namespace CajaMenu.Data;

public interface IEntity
{
    void OnBeforeSaveChanges(ApplicationDbContext context, EntityState state);
}