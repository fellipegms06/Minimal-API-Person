using Microsoft.EntityFrameworkCore;
using Person.Data;
using Person.Migrations;
using Person.Models;

namespace Person.Routes;

    public static class PersonRoute
    {
        public static void PersonRoutes(this WebApplication app)
        {
        var route = app.MapGroup("person");

        route.MapPost("", async (PersonRequest req, PersonContext context) =>
        {
            var person = new PersonModel(req.name, req.age, req.profession, req.graduation);
            await context.AddAsync(person);
            await context.SaveChangesAsync();
        });

        route.MapGet("", async (PersonContext context) =>
        {
            var person = await context.People.ToListAsync();
            return Results.Ok(person);   
        });

        route.MapPut("{id:guid}", async (Guid id, PersonRequest req, PersonContext context) =>
        {
            var person = await context.People.FirstOrDefaultAsync(x => x.Id == id);

            if(person == null) 
                return Results.NotFound();

            person.ChangeAttributes(req.name, req.age);

            await context.SaveChangesAsync();

            return Results.Ok(person);
            
        });

        route.MapDelete("{id:guid}", async (Guid id,PersonContext context) =>
        {
            var person = await context.People.FirstOrDefaultAsync(x => x.Id == id);
            
            if(person == null)
            return Results.NotFound();

            context.People.Remove(person);
            
            await context.SaveChangesAsync();

            return Results.Ok();
            
        });
    }
    }

