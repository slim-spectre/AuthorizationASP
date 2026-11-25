using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

public static class CreateNoteEndpoint
{
    public static void MapCreateNoteEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/notes", async (CreateNoteRequest dto, AppDbContext db, ClaimsPrincipal user) =>
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                return Results.Problem(
                    detail: "Title cannot be empty.",
                    statusCode: StatusCodes.Status400BadRequest
                );
            }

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

            var newNote = new Note
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                Content = dto.Content,
                IsPinned = dto.IsPinned,
                CreatedAt = DateTime.UtcNow,
                UserId = userId,
            };

            db.Notes.Add(newNote);
            await db.SaveChangesAsync();

            var response = new CreateNoteResponse(
                newNote.Id,
                newNote.Title,
                newNote.Content,
                newNote.IsPinned,
                newNote.CreatedAt,
                newNote.UpdatedAt
            );

            return Results.Created($"/notes/{newNote.Id}", response);

        }).RequireAuthorization();
    }


    public record CreateNoteRequest(string Title, string Content, bool IsPinned = false);

    public record CreateNoteResponse(
        Guid Id,
        string Title,
        string Content,
        bool IsPinned,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );
}
