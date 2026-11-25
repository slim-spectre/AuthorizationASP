using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

public static class UpdateNoteEndpoint
{
    public static void MapUpdateNoteEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/notes/{id:guid}", async (Guid id, UpdateNoteRequest dto, AppDbContext db,ClaimsPrincipal user) =>
        {

            var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdClaim, out var userId))
            {
                return Results.Unauthorized();
            }
            var userExists = await db.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
            {
                return Results.Unauthorized();
            }

            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                return Results.Problem(
                    detail: "Unprocesable entity",
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

            var note = await db.Notes.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);
            if (note == null)
            {
                return Results.Problem(
                    detail: $"Note with Id:{id} does not exist",
                    statusCode: StatusCodes.Status404NotFound
                );
            }

            note.Title = dto.Title;
            note.Content = dto.Content;
            note.IsPinned = dto.IsPinned;
            note.UpdatedAt = DateTime.UtcNow;

            await db.SaveChangesAsync();

            var response = new UpdateNoteResponse(
                note.Id,
                note.Title,
                note.Content,
                note.IsPinned,
                note.CreatedAt,
                note.UpdatedAt
            );

            return Results.Ok(response);

        }).RequireAuthorization();
    }
    

    public record UpdateNoteRequest(string Title, string Content, bool IsPinned);

    public record UpdateNoteResponse(
        Guid Id,
        string Title,
        string Content,
        bool IsPinned,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );
}