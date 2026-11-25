using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

public static class DeleteNoteEndpoint
{
    public static void MapDeleteNoteEndpoint (this IEndpointRouteBuilder app)
    {
        app.MapDelete("/notes/{id:guid}", async (Guid id, AppDbContext db,ClaimsPrincipal user) =>
        {

            var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdClaim, out var userId))
            {
                return Results.Unauthorized();
            }

            var deletedCount = await db.Notes
                .Where(n => n.Id == id && n.UserId == userId)
                .ExecuteDeleteAsync();

            if (deletedCount == 0)
            {
                return Results.Problem(
                    detail: $"Note with Id: {id} does not exist.",
                    statusCode: StatusCodes.Status404NotFound
                );
            }
            return Results.NoContent();
            
        }).RequireAuthorization();
    }
}